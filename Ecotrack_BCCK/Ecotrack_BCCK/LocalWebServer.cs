using System;
using System.IO;
using System.Net;
using System.Threading;

public class LocalWebServer
{
    private readonly HttpListener listener;
    private readonly string baseFolder;

    public LocalWebServer(string prefix, string baseFolder)
    {
        listener = new HttpListener();
        listener.Prefixes.Add(prefix);
        this.baseFolder = baseFolder;
    }

    public void Start()
    {
        listener.Start();
        ThreadPool.QueueUserWorkItem(o =>
        {
            try
            {
                while (listener.IsListening)
                {
                    var ctx = listener.GetContext();
                    ThreadPool.QueueUserWorkItem(c => ProcessRequest((HttpListenerContext)c), ctx);
                }
            }
            catch { }
        });
    }

    private void ProcessRequest(HttpListenerContext ctx)
    {
        string urlPath = ctx.Request.Url.LocalPath.TrimStart('/');

        string filePath = Path.Combine(baseFolder, urlPath);

        if (!File.Exists(filePath))
        {
            ctx.Response.StatusCode = 404;
            ctx.Response.Close();
            return;
        }

        byte[] content = File.ReadAllBytes(filePath);
        ctx.Response.ContentType = GetMime(filePath);
        ctx.Response.OutputStream.Write(content, 0, content.Length);
        ctx.Response.Close();
    }

    private string GetMime(string path)
    {
        if (path.EndsWith(".html")) return "text/html";
        if (path.EndsWith(".xml")) return "text/xml";
        if (path.EndsWith(".js")) return "application/javascript";
        if (path.EndsWith(".css")) return "text/css";
        return "application/octet-stream";
    }

    public void Stop()
    {
        listener.Stop();
        listener.Close();
    }



}
