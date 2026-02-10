

using Microsoft.EntityFrameworkCore;

namespace ApiAngularProject.Data
{
    public class StoreContextFactory
    {

        private const string ConnectionString = "Server=srv2\\pupils;DataBase=store_329125603;Integrated Security=SSPI;" +
        "Persist Security Info=False;TrustServerCertificate=true";

        public static StoreContext CreateContext()
        {
            var optionsBuilder = new DbContextOptionsBuilder<StoreContext>();
            optionsBuilder.UseSqlServer(ConnectionString);
            return new StoreContext(optionsBuilder.Options);
        }
    }
}
