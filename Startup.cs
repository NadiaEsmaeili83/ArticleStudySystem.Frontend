
using Microsoft.AspNetCore.Builder;
using Wisej.Core;

namespace ArticleStudySystem.Frontend;

public class Startup
{
    public void Configure(IApplicationBuilder app)
    {
        app.UseWisej();
        app.UseFileServer();
    }
}
