using Dapper;
using eCommerce.Core.DTO;
using eCommerce.Core.Entities;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Infrastructure.DbContext;

namespace eCommerce.Infrastructure;

internal class UsersRepository : IUserRepository
{

    private readonly DapperDbContext _dbContext;
    public UsersRepository(DapperDbContext dbContext)
    {
        _dbContext = dbContext;
    }



    public async Task<ApplicationUser?> AddUser(ApplicationUser user)
    {
        //Generate a new Unique UserId for the user
        user.UserId = Guid.NewGuid();        
        // Use unquoted, lowercase identifiers (Postgres folds unquoted names to lowercase)
        string sql = "INSERT INTO public.\"Users\"(\"UserId\", \"Email\", \"Password\", \"PersonName\", \"Gender\") VALUES (@UserId, @Email, @Password, @PersonName, @Gender)";

       int rowsAffected = await _dbContext.DbConnection.ExecuteAsync(sql, user);

       if(rowsAffected > 0)        
            return user;        
        else 
            return null;
            
    }

    public async Task<ApplicationUser?> GetUserByEmailAndPassword(string? email, string? password)
    {
        string sql = "SELECT * FROM public.\"Users\" WHERE \"Email\" = @Email AND \"Password\" = @Password";
        ApplicationUser? user = await _dbContext.DbConnection.QueryFirstOrDefaultAsync<ApplicationUser>(sql, new { Email = email, Password = password });

        return user;
    }
}

