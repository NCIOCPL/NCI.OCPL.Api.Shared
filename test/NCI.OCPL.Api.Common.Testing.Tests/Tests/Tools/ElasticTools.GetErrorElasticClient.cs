using System.Threading.Tasks;

using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.QueryDsl;
using Xunit;

namespace NCI.OCPL.Api.Common.Testing
{
  public partial class ElasticToolsTest
  {
    /// <summary>
    /// Verify that simulated Elasticsearch status codes are preserved and classified by HTTP success.
    /// </summary>
    /// <param name="returnCode">The simulated response status code.</param>
    /// <param name="expectedSuccess">Whether the simulated response status is successful.</param>
    [Theory]
    [InlineData(200, true)]
    [InlineData(204, true)]
    [InlineData(400, false)]
    [InlineData(403, false)]
    [InlineData(404, false)]
    [InlineData(408, false)]
    public async Task GetErrorElasticClient_ReturnsConfiguredStatusCode(int returnCode, bool expectedSuccess)
    {
      ElasticsearchClient client = ElasticTools.GetErrorElasticClient(returnCode);
      SearchRequest request = new SearchRequest("someIndex")
      {
        Query = new TermQuery { Field = "someField", Value = "someValue" }
      };

      SearchResponse<TestType> response = await client.SearchAsync<TestType>(request, TestContext.Current.CancellationToken);

      Assert.Equal(returnCode, response.ApiCallDetails.HttpStatusCode);
      Assert.Equal(expectedSuccess, response.ApiCallDetails.HasSuccessfulStatusCode);
    }
  }
}
