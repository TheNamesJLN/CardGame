using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Models.Models;
using Models.Models.Dtos;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebApi.Services;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class AccountsController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly PlayersService _playersService;
        private readonly DeckService _deckService;

        public AccountsController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager, PlayersService playersService, DeckService deckService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _playersService = playersService;
            _deckService = deckService;
        }

        //Action pour l'enregistrement d'un compte utilisateur pour un nouveau joueur
        [HttpPost]
        public async Task<ActionResult<LoginSuccessDTO>> Register(RegisterDTO registerDTO)
        {
            // Vérifie que le mot de passe et la confirmation de mot de passe sont identiques. Renvoie un message d'erreur sinon.
            if (registerDTO.Password != registerDTO.PasswordConfirm)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { Error = "Le mot de passe et la confirmation ne sont pas identiques!" });
            }

            // L'utilisateur enregistré
            IdentityUser user = new IdentityUser()
            {
                UserName = registerDTO.Username,
                Email = registerDTO.Email
            };
            IdentityResult identityResult = await _userManager.CreateAsync(user, registerDTO.Password);

            // S'il y a des erreurs dans la création du compte, un message d'erreur est envoyé.
            if (!identityResult.Succeeded)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { Error = identityResult.Errors });
            }
            _playersService.CreatePlayer(user);
            Player player = _playersService.GetPlayerFromUserId(user.Id);
            _deckService.CreateStartingDeck(player.UserId);

            // Étant donné qu'un register doit automatiquement faire un login de l'utilisateur, nous allons retourner la méthode Login
            LoginDTO loginDTO = new LoginDTO()
            {
                Username = registerDTO.Username,
                Password = registerDTO.Password
            };

            return await Login(loginDTO);
        }

        [HttpPost]
        public async Task<ActionResult<LoginSuccessDTO>> Login(LoginDTO loginDTO)
        {
            // Nous recherchons si l'utilisateur essayant de se connecter existe ou non.
            var result = await _signInManager.PasswordSignInAsync(loginDTO.Username, loginDTO.Password, true, lockoutOnFailure: false);

            // S'il existe, le serveur renvoie le token, l'id du joueur lié à l'utilisateur et le nom du joueur.
            if (result.Succeeded)
            {
                // Obtenir le joueur lié à l'utilisateur essayant de se connecter
                Player player = _playersService.GetPlayerFromUserName(loginDTO.Username);

                // Nous ajoutons simplement le NameIdentifier dans les claims. Il n'y aura pas de rôle pour les utilisateurs du WebAPI.
                List<Claim> authClaims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, player.UserId)
                };

                SymmetricSecurityKey signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("C'est tellement la meilleure cle qui a jamais ete cree dans l'histoire de l'humanite (doit etre longue)"));

                //voir avec les gars si on peut utiliser ca a la place de mettre en dur l'issuer (surement pas ideal)
                string issuer = this.Request.Scheme + "://" + this.Request.Host;
                //string issuer = "https://localhost:7179";
                DateTime expirationTime = DateTime.Now.AddMinutes(30);

                JwtSecurityToken token = new JwtSecurityToken(
                    issuer: issuer,
                    audience: null,
                    claims: authClaims,
                    expires: expirationTime,
                    signingCredentials: new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256Signature)
                );

                string tokenString = new JwtSecurityTokenHandler().WriteToken(token);

                LoginSuccessDTO infosSent = new LoginSuccessDTO()
                {
                    Token = tokenString,
                    PlayerId = player.Id,
                    PlayerName = player.Name
                };

                //_userManager.
                return Ok(infosSent);
            }
            return NotFound(new { Error = "L'utilisateur est introuvable ou le mot de passe ne concorde pas" });
        }

        [Authorize]
        [HttpGet]
        public ActionResult<string[]> PrivateData()
        {
            return new string[] { "figue", "banane", "noix" };
        }
    }
}
