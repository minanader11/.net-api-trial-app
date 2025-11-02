using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace ApiApp.Data
{
    public class Product
    {
  //      id int primary key identity,
  //name nvarchar(50) not null,
  //sku varchar(50) not null

        public required int Id { get; set; }
        public required string Name { get; set; }
            public required string Sku { get; set; }
    }
}
