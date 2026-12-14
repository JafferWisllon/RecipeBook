
namespace WebApiTests.Resources;

public class UserIdentityManager
{
    private readonly RecipeBook.Domain.Entities.User _user;
    private readonly RecipeBook.Domain.Entities.Recipe _recipe;
    private readonly string _password;
    private readonly string _accessToken;
    public UserIdentityManager(
        RecipeBook.Domain.Entities.User user, 
        string password, 
        string accessToken, 
        RecipeBook.Domain.Entities.Recipe recipe)
    {
        _user = user;
        _password = password;
        _accessToken = accessToken;
        _recipe = recipe;
    }

    public Guid GetId() => _user.Id;
    public string GetName() => _user.Name;
    public string GetEmail() => _user.Email;
    public string GetPassword() => _password;
    public string GetAccessToken() => _accessToken;
    public RecipeBook.Domain.Entities.Recipe GetRecipe() => _recipe;
}
