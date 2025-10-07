using be_devextreme_starter.Data.Models;
using be_devextreme_starter.DTOs;
using be_devextreme_starter.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace be_devextreme_starter.Controllers
{
    [ApiController]
    [Route("api/navigation")]
    [AllowAnonymous]
    [IgnoreAntiforgeryToken]
    [Tags("Navigation")]
    public class NavigationApiController : ControllerBase
    {
        private readonly DataEntities _db;
        private readonly IAuditService _auditService;
        public NavigationApiController(DataEntities context, IAuditService auditService)
        {
            _db = context;
            _auditService = auditService;
        }

        /// <summary>
        /// Get all active navigation.
        /// </summary>
        [HttpGet]
        public async Task<object> Get()
        {
            List<NavigationDTO> navigationDTOs = new List<NavigationDTO>();
            navigationDTOs.Add(new NavigationDTO
            {
                Text = "Summary",
                Path = "/dashboard-summary",
                Icon = "chart"
            });
            navigationDTOs.Add(new NavigationDTO
            {
                Text = "User Management",
                Path = "/user",
                Icon = "user"
            });
            navigationDTOs.Add(new NavigationDTO
            {
                Text = "Contacts",
                Path = "/contact",
                Icon = "user"
            });
            navigationDTOs.Add(new NavigationDTO
            {
                Text = "Forms",
                Icon = "edit",
                Expanded = false,
                Items = new List<NavigationItems>
                {
                    new NavigationItems
                    {
                        Text = "Form Templates",
                        Icon = "edit",
                        Path = "/form-templates"
                    },
                }
            });
            navigationDTOs.Add(new NavigationDTO
            {
                Text = "Authentication",
                Icon = "user",
                Expanded = false,
                Items = new List<NavigationItems>
                {
                    new NavigationItems
                    {
                        Text = "Forgot Password",
                        Icon = "key",
                        Path = "/forgot-password"
                    },
                }
            });

            // Return data dalam format yang bisa diproses DevExtreme
            return Ok(ApiResponse<List<NavigationDTO>>.Ok(navigationDTOs));
        }
    }
}
