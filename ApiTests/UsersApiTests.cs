using NUnit.Framework;
using System.Net.Http;
using System.Threading.Tasks;

public class UsersApiTests
{
    [Test]
    public async Task Should_Get_Users()
    {
        var client = new HttpClient();

        var response = await client.GetAsync("https://jsonplaceholder.typicode.com/users");

        Assert.IsTrue(response.IsSuccessStatusCode);
    }
}