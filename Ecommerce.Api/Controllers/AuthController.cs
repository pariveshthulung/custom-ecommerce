using System.Diagnostics;

namespace Ecommerce.Api.Controllers;

public class AuthController(ISender sender, ILogger<AuthController> logger, IMapper mapper)
    : EcommerceControllerBase(mapper, sender)
{
    private const string _swaggerOperationTag = "auth";
    private readonly ActivitySource ActivitySource = new("MyApp.PaymentService");

    [HttpPost("auth/login")]
    [SwaggerOperation(
        Summary = "User authentication",
        Description = "Authenticate user and return token",
        OperationId = "Auth.Login",
        Tags = [_swaggerOperationTag]
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "User authentication", typeof(LoginCommand.Response))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid username and password")]
    [SwaggerResponse(
        StatusCodes.Status500InternalServerError,
        "Application failed to process the request"
    )]
    public async Task<IActionResult> Login(LoginDto loginDto, CancellationToken cancellationToken)
    {
        using var activity = ActivitySource.StartActivity("login-try");
        try
        {
            activity?.SetTag("auth.login", "user_login");
            activity?.AddEvent(new ActivityEvent("user login stated"));

            var command = Mapper.Map<LoginCommand.Command>(loginDto);
            var response = await Sender.Send(command, cancellationToken);
            if (response.Success)
            {
                Response.Cookies.Append(
                    "authToken",
                    response.Data.accessToken,
                    new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.Strict,
                        Expires = DateTime.UtcNow.AddHours(1)
                    }
                );
            }
            activity?.AddEvent(new ActivityEvent("login successfull"));

            return response.Success ? Ok(response) : response.ToProblemDetail();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error login in user");
            throw;
        }
    }

    [HttpPost("auth/register")]
    [SwaggerOperation(
        Summary = "Register user",
        Description = "Register new user and return id",
        OperationId = "Auth.Register",
        Tags = [_swaggerOperationTag]
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "Register user", typeof(Guid))]
    [SwaggerResponse(
        StatusCodes.Status500InternalServerError,
        "Application failed to process the request"
    )]
    public async Task<IActionResult> Register(
        RegisterDto registerDto,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var command = Mapper.Map<RegisterCommand.Command>(registerDto);
            var response = await Sender.Send(command, cancellationToken);
            return Ok(new { userGuid = response.Data.UserGuid });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error Registering new user");
            throw;
        }
    }

    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [HttpPost("auth/add-user")]
    [SwaggerOperation(
        Summary = "Add new user/employee ",
        Description = "Add new user and return id",
        OperationId = "Auth.Add",
        Tags = [_swaggerOperationTag]
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "Add new user", typeof(Guid))]
    [SwaggerResponse(
        StatusCodes.Status500InternalServerError,
        "Application failed to process the request"
    )]
    public async Task<IActionResult> AddUser(
        AddUserDto addUserDto,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var response = await Sender.Send(addUserDto.ToCommand(), cancellationToken);
            // Identity failures (e.g. DuplicateUserName) come back as a failed result, not an exception.
            return response.Success
                ? Ok(new { userGuid = response.Data.UserGuid })
                : response.ToProblemDetail();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error Registering new user");
            throw;
        }
    }
}
