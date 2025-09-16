# Encryption Module Example

```c#
// 1) Derive or provide a 32‑byte key.  
//    Here we derive one from a password and random salt:
var (salt, key) = CryptoHelper.DeriveKey("MyStrongPassword!");

// 2) Encrypt
string secret = "Hello, world!";
string encrypted = CryptoHelper.EncryptString(secret, key);
// Store `encrypted` and also the `salt` somewhere safe

// 3) Later, recreate the key from the same password & salt:
byte[] sameKey = CryptoHelper.DeriveKey("MyStrongPassword!", salt);

// 4) Decrypt
string roundtrip = CryptoHelper.DecryptString(encrypted, sameKey);
Console.WriteLine(roundtrip);  // "Hello, world!"
```

