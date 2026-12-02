using System;
using System.Collections.Generic;
using System.Text;

namespace mcp_demo.Data
{
    public record Order(int Id, int CustomerId, string Product,decimal Price, decimal Discount, decimal Total, DateTime date)
    {
    }
}
