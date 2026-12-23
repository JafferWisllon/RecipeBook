using Microsoft.Extensions.DependencyInjection;
using RecipeBook.Application.Mappings;
using RecipeBook.Application.UseCases.Login.WithEmailAndPassword;
using RecipeBook.Application.UseCases.PasswordRecovery.RequestCode;
using RecipeBook.Application.UseCases.PasswordRecovery.ResetPassword;
using RecipeBook.Application.UseCases.Recipe.DeleteById;
using RecipeBook.Application.UseCases.Recipe.Filter;
using RecipeBook.Application.UseCases.Recipe.GetById;
using RecipeBook.Application.UseCases.Recipe.Recent;
using RecipeBook.Application.UseCases.Recipe.Register;
using RecipeBook.Application.UseCases.Recipe.UpdateRecipeById;
using RecipeBook.Application.UseCases.User.ChangePassword;
using RecipeBook.Application.UseCases.User.Profile;
using RecipeBook.Application.UseCases.User.Register;
using RecipeBook.Application.UseCases.User.Update;

namespace RecipeBook.Application;

public static class DependencyInjectionExtension
{
    public static void AddApplication(this IServiceCollection service)
    {
        MapsterConfiguration.Configure();

        service.AddUseCases();
    }

    private static void AddUseCases(this IServiceCollection service)
    {
        service.AddScoped<IRegisterUserAccountUseCase, RegisterUserAccountUseCase>();
        service.AddScoped<ILoginWithEmailAndPasswordUseCase, LoginWithEmailAndPasswordUseCase>();
        service.AddScoped<IGetUserProfileUseCase, GetUserProfileUseCase>();
        service.AddScoped<IChangePasswordUseCase, ChangePasswordUseCase>();
        service.AddScoped<IUpdateUserUseCase, UpdateUserUseCase>();

        service.AddScoped<IRegisterRecipeUseCase, RegisterRecipeUseCase>();
        service.AddScoped<IGetRecipeByIdUseCase, GetRecipeByIdUseCase>();
        service.AddScoped<IDeleteRecipeByIdUseCase, DeleteRecipeByIdUseCase>();
        service.AddScoped<IUpdateRecipeByIdUseCase, UpdateRecipeByIdUseCase>();
        service.AddScoped<IGetRecentRecipeUseCase, GetRecentRecipeUseCase>();
        service.AddScoped<IFilterRecipesUseCase, FilterRecipesUseCase>();

        service.AddScoped<IRequestPasswordRecoveryCodeUseCase, RequestPasswordRecoveryCodeUseCase>();
        service.AddScoped<IResetPasswordUseCase, ResetPasswordUseCase>();
    }
}