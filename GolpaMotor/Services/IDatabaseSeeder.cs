using System.Threading.Tasks;

namespace GolpaMotor.Services
{
    public interface IDatabaseSeeder
    {
        Task SeedAsync();
    }
}
