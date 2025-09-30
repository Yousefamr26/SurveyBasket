using SurveyBasket.Contracts.Users;
using SurveyBasket.Contracts.Authentication;
using SurveyBasket.Contracts.Questions;

namespace SurveyBasket.Mapping;

public class MappingConfigurations : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<QuestionRequest, Question>()
            .Map(dest => dest.Answers, src => src.Answers.Select(answer => new Answer { Content = answer }));

        config.NewConfig<RegisterRequest, ApplicationUser>()
            .Map(dest => dest.UserName, src => src.Email);

        config.NewConfig<(ApplicationUser user, IList<string> roles), UserResponse>()
            .Map(dest => dest, src => src.user)
            .Map(dest => dest.Roles, src => src.roles);

        config.NewConfig<CreateUserRequest, ApplicationUser>()
            .Map(dest => dest.UserName, src => src.Email)
            .Map(dest => dest.EmailConfirmed, src => true);

        config.NewConfig<UpdateUserRequest, ApplicationUser>()
            .Map(dest => dest.UserName, src => src.Email)
            .Map(dest => dest.NormalizedUserName, src => src.Email.ToUpper());

        // ✅ Mapping for AuthResponse (Google / External login)
        config.NewConfig<(ApplicationUser user, string token, int expiresIn, string refreshToken, DateTime refreshTokenExpiration), AuthResponse>()
            .Map(dest => dest.Id, src => src.user.Id)
            .Map(dest => dest.Email, src => src.user.Email)
            .Map(dest => dest.FirstName, src => src.user.FirstName)
            .Map(dest => dest.LastName, src => src.user.LastName)
            .Map(dest => dest.Token, src => src.token)
            .Map(dest => dest.ExpiresIn, src => src.expiresIn)
            .Map(dest => dest.RefreshToken, src => src.refreshToken)
            .Map(dest => dest.RefreshTokenExpiration, src => src.refreshTokenExpiration);
    }
}
