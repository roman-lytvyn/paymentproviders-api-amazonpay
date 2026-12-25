using System.Security.Cryptography;
using System.Text;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Security;

namespace PaymentProviders.Api.AmazonPay.Auth;

/// <summary>
/// Signs requests the way Amazon Pay expects: the canonical request is hashed into the string to sign, which is signed with
/// RSASSA-PSS, SHA-256 and a salt of 20 or 32 bytes (by algorithm) and written as Base64.
/// </summary>
internal sealed class AmazonPaySigner
{
	private const string Unreserved = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-_.~";

	private readonly AsymmetricKeyParameter _key;

	private readonly int _saltLength;

	private readonly SecureRandom _random = new();

	public AmazonPaySigner(string privateKey, string algorithm)
	{
		_saltLength = AmazonPayAlgorithms.SaltLength(algorithm) ?? throw new ArgumentException($"Algorithm must be {AmazonPayAlgorithms.RsassaPssV2} or {AmazonPayAlgorithms.RsassaPss}.", nameof(algorithm));
		Algorithm = algorithm;
		_key = ReadKey(privateKey);
	}

	public string Algorithm { get; }

	public static bool IsValid(string? privateKey)
	{
		try
		{
			ReadKey(privateKey);
			return true;
		}
		catch (ArgumentException)
		{
			return false;
		}
	}

	/// <summary>The Base64 signature of the text.</summary>
	public string Sign(string stringToSign)
	{
		var bytes = Encoding.UTF8.GetBytes(stringToSign);
		var signer = new PssSigner(new RsaEngine(), new Sha256Digest(), _saltLength);
		signer.Init(true, new ParametersWithRandom(_key, _random));
		signer.BlockUpdate(bytes, 0, bytes.Length);
		return Convert.ToBase64String(signer.GenerateSignature());
	}

	/// <summary>The text that is signed: the algorithm name and the hex SHA-256 hash of the canonical request.</summary>
	public string StringToSign(string canonicalRequest) => Algorithm + "\n" + Hash(canonicalRequest);

	/// <summary>
	/// The canonical request: method, path, query, headers, the names of the signed headers and the hash of the body, each on its own line.
	/// </summary>
	/// <param name="method">The HTTP method in capitals.</param>
	/// <param name="path">The path of the address, unescaped.</param>
	/// <param name="query">The query string without the question mark, as sent.</param>
	/// <param name="headers">The signed headers by lower-case name.</param>
	/// <param name="body">The body as it is sent; empty when there is none.</param>
	public static string CanonicalRequest(string method, string path, string? query, IDictionary<string, string> headers, string body)
	{
		var names = headers.Keys.OrderBy(name => name, StringComparer.OrdinalIgnoreCase).ToList();
		var canonicalHeaders = new StringBuilder();
		foreach (var name in names)
			canonicalHeaders.Append(Collapse(name.ToLowerInvariant())).Append(':').Append(Collapse(headers[name])).Append('\n');

		return method + "\n" + Encode(path, true) + "\n" + CanonicalQuery(query) + "\n" + canonicalHeaders + "\n" +
			string.Join(";", names.Select(name => name.ToLowerInvariant())) + "\n" + Hash(body);
	}

	/// <summary>The value of the <c>Authorization</c> header.</summary>
	public string Authorization(string publicKeyId, IEnumerable<string> signedHeaders, string signature) =>
		$"{Algorithm} PublicKeyId={publicKeyId}, SignedHeaders={string.Join(";", signedHeaders.OrderBy(name => name, StringComparer.OrdinalIgnoreCase).Select(name => name.ToLowerInvariant()))}, Signature={signature}";

	private static string CanonicalQuery(string? query)
	{
		if (string.IsNullOrEmpty(query))
			return "";

		var pairs = new SortedDictionary<string, List<string>>(StringComparer.Ordinal);
		foreach (var part in query!.TrimStart('?').Split(new[] { '&' }, StringSplitOptions.RemoveEmptyEntries))
		{
			var index = part.IndexOf('=');
			var name = Encode(Uri.UnescapeDataString(index < 0 ? part : part.Substring(0, index)), false);
			var value = Encode(index < 0 ? "" : Uri.UnescapeDataString(part.Substring(index + 1)), false);
			if (!pairs.TryGetValue(name, out var values))
				pairs[name] = values = new List<string>();
			values.Add(value);
		}

		return string.Join("&", pairs.SelectMany(pair => pair.Value.OrderBy(value => value, StringComparer.Ordinal).Select(value => pair.Key + "=" + value)));
	}

	internal static string Encode(string text, bool path)
	{
		if (path)
		{
			while (text.Contains("//"))
				text = text.Replace("//", "/");
		}

		var encoded = new StringBuilder();
		foreach (var b in Encoding.UTF8.GetBytes(text))
		{
			var c = (char)b;
			if (Unreserved.IndexOf(c) >= 0 || (path && c == '/'))
				encoded.Append(c);
			else
				encoded.Append('%').Append(b.ToString("X2"));
		}

		return encoded.ToString();
	}

	private static string Collapse(string text) => System.Text.RegularExpressions.Regex.Replace(text.Trim(), "\\s+", " ");

	private static string Hash(string text)
	{
		using var sha = SHA256.Create();
		var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(text));
		return string.Concat(hash.Select(b => b.ToString("x2")));
	}

	private static AsymmetricKeyParameter ReadKey(string? privateKey)
	{
		if (string.IsNullOrWhiteSpace(privateKey))
			throw new ArgumentException("PrivateKey is required.");

		object? item;
		try
		{
			using var reader = new StringReader(privateKey);
			item = new PemReader(reader).ReadObject();
		}
		catch (Exception ex) when (ex is IOException or PemException or InvalidCipherTextException)
		{
			throw new ArgumentException("PrivateKey must be an RSA private key in PEM format.");
		}

		var key = item is AsymmetricCipherKeyPair pair ? pair.Private : item as AsymmetricKeyParameter;
		if (key is not RsaKeyParameters { IsPrivate: true })
			throw new ArgumentException("PrivateKey must be an RSA private key in PEM format.");

		return key;
	}
}
