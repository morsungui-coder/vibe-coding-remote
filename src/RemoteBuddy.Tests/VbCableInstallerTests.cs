// Copyright (C) 2026 Remote Buddy Contributors
// SPDX-License-Identifier: GPL-3.0-only

using System.Net;
using System.Net.Http;
using System.IO;
using System.Security.Cryptography;
using RemoteBuddy.Platform.Windows.Audio;
using Xunit;

namespace RemoteBuddy.Tests;

public class VbCableInstallerTests
{
    private static readonly Uri Mirror = new("https://remote.zfdang.com/downloads/drivers/VBCABLE_Driver_Pack46.zip");
    private static readonly Uri Official = new("https://download.vb-audio.com/Download_CABLE/VBCABLE_Driver_Pack46.zip");
    private static readonly byte[] Package = [1, 2, 3];
    private static readonly string ExpectedHash = Convert.ToHexString(SHA256.HashData(Package));

    [Fact]
    public async Task DownloadUsesVerifiedVendorPackage()
    {
        using var handler = new PackageHandler(_ => CreateResponse(Package));
        using var client = new HttpClient(handler);
        Assert.Equal(Package, await VbCableInstaller.DownloadVerifiedAsync(client, [Official], ExpectedHash));
        Assert.Equal([Official], handler.Requests);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task VendorFailureDoesNotContactAMirror(bool missing)
    {
        using var handler = new PackageHandler(_ => missing
            ? new HttpResponseMessage(HttpStatusCode.NotFound) : CreateResponse([4, 5, 6]));
        using var client = new HttpClient(handler);
        await Assert.ThrowsAsync<IOException>(() => VbCableInstaller.DownloadVerifiedAsync(client, [Official], ExpectedHash));
        Assert.Equal([Official], handler.Requests);
    }

    [Fact]
    public async Task RejectMirrorBeforeConnecting()
    {
        using var handler = new PackageHandler(_ => CreateResponse(Package));
        using var client = new HttpClient(handler);
        await Assert.ThrowsAsync<IOException>(() => VbCableInstaller.DownloadVerifiedAsync(client, [Mirror], ExpectedHash));
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task RejectRedirectToMirror()
    {
        using var handler = new PackageHandler(_ => new HttpResponseMessage(HttpStatusCode.Redirect)
            { Headers = { Location = Mirror } });
        using var client = new HttpClient(handler);
        await Assert.ThrowsAsync<IOException>(() => VbCableInstaller.DownloadVerifiedAsync(client, [Official], ExpectedHash));
        Assert.Equal([Official], handler.Requests);
    }

    [Theory]
    [InlineData("https://download.vb-audio.com/Download_CABLE/VBCABLE_Driver_Pack46.zip", true)]
    [InlineData("https://remote.zfdang.com/downloads/drivers/VBCABLE_Driver_Pack46.zip", false)]
    [InlineData("https://download.vb-audio.com:8443/file.zip", false)]
    [InlineData("https://username@download.vb-audio.com/file.zip", false)]
    [InlineData("http://download.vb-audio.com/file.zip", false)]
    [InlineData("https://evil.example.com/file.zip", false)]
    public void IsTrustedDownloadUri_EnforcesHttpsAndAllowedHosts(string uri, bool expected)
    {
        Assert.Equal(expected, VbCableInstaller.IsTrustedDownloadUri(new Uri(uri)));
    }

    private static HttpResponseMessage CreateResponse(byte[] bytes) =>
        new(HttpStatusCode.OK) { Content = new ByteArrayContent(bytes) };

    private sealed class PackageHandler(Func<Uri, HttpResponseMessage> respond) : HttpMessageHandler
    {
        public List<Uri> Requests { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var uri = request.RequestUri!;
            Requests.Add(uri);
            return Task.FromResult(respond(uri));
        }
    }
}
