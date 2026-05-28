using System.Net;
using Amazon.Lambda.Core;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Annotations;
using Amazon.Lambda.Annotations.APIGateway;
using ApiSeriesAWSCrud.Repositories;
using ApiSeriesAWSCrud.Models;
using System.Threading.Tasks;
using Newtonsoft.Json;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace ApiSeriesAWSCrud;

public class Functions
{
    private RepositorySeries repository;

    /// <summary>
    /// Default constructor that Lambda will invoke.
    /// </summary>
    public Functions(RepositorySeries repository)
    {
        this.repository = repository;
    }


    /// <summary>
    /// A Lambda function to respond to HTTP Get methods from API Gateway
    /// </summary>
    /// <remarks>
    /// This uses the <see href="https://github.com/aws/aws-lambda-dotnet/blob/master/Libraries/src/Amazon.Lambda.Annotations/README.md">Lambda Annotations</see> 
    /// programming model to bridge the gap between the Lambda programming model and a more idiomatic .NET model.
    /// 
    /// This automatically handles reading parameters from an APIGatewayProxyRequest
    /// as well as syncing the function definitions to serverless.template each time you build.
    /// 
    /// If you do not wish to use this model and need to manipulate the API Gateway 
    /// objects directly, see the accompanying Readme.md for instructions.
    /// </remarks>
    /// <param name="context">Information about the invocation, function, and execution environment</param>
    /// <returns>The response as an implicit <see cref="APIGatewayProxyResponse"/></returns>
    [LambdaFunction]
    [RestApi(LambdaHttpMethod.Get, "/")]
    public async Task<IHttpResult> Get(ILambdaContext context)
    {
        context.Logger.LogInformation("Handling the 'Get' Request");
        List<Serie> series = await this.repository.GetSeriesAsync();

        string json = JsonConvert.SerializeObject(series);

        return HttpResults.Ok(json);
    }

    [LambdaFunction]
    [RestApi(LambdaHttpMethod.Get, "/{id}")]
    public async Task<IHttpResult> GetById(int id, ILambdaContext context)
    {
        context.Logger.LogInformation("Handling the 'GetById' Request");
        Serie serie = await this.repository.FindSerieAsync(id);
        if (serie == null)
        {
            return HttpResults.NotFound();
        }
        string json = JsonConvert.SerializeObject(serie);
        return HttpResults.Ok(json);
    }

    [LambdaFunction]
    [RestApi(LambdaHttpMethod.Post, "/")]
    public async Task<IHttpResult> Post([FromBody] Serie serie, ILambdaContext context)
    {
        context.Logger.LogInformation("Handling the 'Post' Request");
        await this.repository.CreateSerieAsync(serie);

        string json = JsonConvert.SerializeObject(serie);
        return HttpResults.Ok(json);
    }

    [LambdaFunction]
    [RestApi(LambdaHttpMethod.Put, "/{id}")]
    public async Task<IHttpResult> Put(int id, [FromBody] Serie serie, ILambdaContext context)
    {
        context.Logger.LogInformation("Handling the 'Put' Request");
        serie.IdSerie = id;
        Serie updatedSerie = await this.repository.UpdateSerieAsync(serie);

        if (updatedSerie == null)
        {
            return HttpResults.NotFound();
        }

        string json = JsonConvert.SerializeObject(updatedSerie);
        return HttpResults.Ok(json);
    }

    [LambdaFunction]
    [RestApi(LambdaHttpMethod.Delete, "/{id}")]
    public async Task<IHttpResult> Delete(int id, ILambdaContext context)
    {
        context.Logger.LogInformation("Handling the 'Delete' Request");
        int result = await this.repository.DeleteSerieAsync(id);

        if (result == 0)
        {
            return HttpResults.NotFound();
        }

        return HttpResults.Ok();
    }
}
