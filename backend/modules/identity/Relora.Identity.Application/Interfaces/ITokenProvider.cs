using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Relora.Identity.Application.Interfaces;

public interface ITokenProvider
{
    string GenerateAccessToken(Domain.User user);
    string GenerateRefreshToken();
}
