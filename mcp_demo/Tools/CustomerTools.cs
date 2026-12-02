using mcp_demo.Data;
using ModelContextProtocol.Server;
using System.ComponentModel;

internal class CustomerTools()
{
    //buscar proceso apartuir del puerto de inspector mcp
    //netstat -ano | findstr :6274

    //mata proceso apartuir del puerto de inspector mcp
    //taskkill /PID 12345 /F

    // This is the entry point for the MCP server. It will be called when the server is started.
    //dotnet build "D:\proyectos MCP\mcp_demo\mcp_demo\mcp_demo.csproj" && dotnet run --project "D:\proyectos MCP\mcp_demo\mcp_demo\mcp_demo.csproj"

    //inicia inspector de mcp_demo
    //npx @modelcontextprotocol/inspector dotnet run --project "D:\proyectos_MCP\mcp_demo\mcp_demo\mcp_demo.csproj"


    /*     
        dotnet build "D:\proyectos_MCP\mcp_demo\mcp_demo\mcp_demo.csproj"
        npx @modelcontextprotocol/inspector dotnet run --project "D:\proyectos_MCP\mcp_demo\mcp_demo\mcp_demo.csproj"
        dotnet publish "D:\proyectos_MCP\mcp_demo\mcp_demo\mcp_demo.csproj" -c Release -r win-x64 --self-contained true -o "D:\proyectos_MCP\publicacion"
        dotnet publish -c Release -o publish
     */


    private CustomerRepository repository = new CustomerRepository();

    [McpServerTool]
    [Description("Get single customer by their unique id. Return the customer object.")]
    public Customer? GetCustomerById(
        [Description("The unique identifier of the customer to retrieve.")] int id) =>
        repository.GetCustomerById(id);


    [McpServerTool]
    [Description("Search customers by their name or email. Return null if no customer is found.")]
    public IEnumerable<Customer>? SearchCustomers(
        [Description("The name of the customer or their email.")] string query)=>    
        repository.Search(query);


    [McpServerTool]
    [Description("Return the order history for the customer by their unique id. Return a list of orders.")]
    public IEnumerable<Order>? SearchOrders(
        [Description("The customer id whom the orders belong to.")] int customerID) =>
        repository.GetOrdersForCustomer(customerID);


    [McpServerTool]
    [Description("envia una respuesta demo")]
    public string Ping() => "pong";


}
