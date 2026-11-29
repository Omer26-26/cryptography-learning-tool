# Cryptography Learning Tool

A Windows Forms course project for exploring classical ciphers with the 29-letter Turkish alphabet. The interface is in English; the Turkish alphabet is retained because it is part of the algorithms and sample keys.

## Features

- Caesar, Affine, substitution, columnar transposition, permutation, route, Rail Fence, Vigenère, Hill, and Four-Square examples.
- A small-number RSA demonstration with editable `p`, `q`, and key values.
- Optional SMTP/IMAP experiments using account details entered in the interface. No account credentials are stored in this repository.

## Run

Requires Windows and the .NET 9 SDK. The first build restores MailKit from NuGet.

```powershell
dotnet run --project CryptographyLearningTool.csproj
```

Select a method, enter text and the relevant key, then choose **Encrypt** or **Decrypt**. `CipherEngine.cs` contains the classical cipher logic; `Form1.cs` contains the interface behavior. The email features need a mail account and provider configuration supplied at runtime.

## Educational scope

This is an algorithm demonstration, not a secure messaging product. Classical ciphers and the sample RSA implementation must not protect real secrets. Input is normalized to the Turkish alphabet, so spaces, punctuation, and unsupported characters are discarded. The RSA routine uses small integers and does not implement modern padding.

This publication copy excludes the original build output, downloaded packages, logs, and course PDF. The project builds, but the individual cipher and email flows have not been manually tested end to end in this publication copy.
