using System.Net.Http;
using System.Text.Json;
namespace RhythmPlus;
public static class Updater {
 static readonly HttpClient Client=new();
 public static async Task<string> CheckAsync(){
 using var req=new HttpRequestMessage(HttpMethod.Get,"https://api.github.com/repos/Allvexn/Rhythm-/releases/latest");
 req.Headers.UserAgent.ParseAdd("RhythmPlus/1.0");
 using var res=await Client.SendAsync(req);
 if(res.StatusCode==System.Net.HttpStatusCode.NotFound)return "No published release yet";
 res.EnsureSuccessStatusCode();
 using var doc=JsonDocument.Parse(await res.Content.ReadAsStringAsync());
 return "Latest release: "+doc.RootElement.GetProperty("tag_name").GetString();
 }
}
