using System;
using System.Collections.Generic;
using System.Text;

namespace mcp_demo.Data
{
    public record Customer(int Id, string Name, string Email,string Country)
    {
    }
}
