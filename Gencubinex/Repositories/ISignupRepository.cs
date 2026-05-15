using Gencubinex.Models;

namespace Gencubinex.Repositories
{
    public interface ISignupRepository
    {
        //void RegisterUser(SignupModel model);
        //Task RegisterUser(SignupModel model);

        Task<bool> SaveUser(SignupModel model);
        Task<bool> SaveUser1(SignupModel model);

    }
}
