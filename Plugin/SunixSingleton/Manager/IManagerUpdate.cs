using Cysharp.Threading.Tasks;

namespace SunixUIFramework
{
    public interface IManagerAsyncInit : IManager
    {
        UniTask<bool> ManagerAsyncInit();
    }
    
    public interface IManagerUpdate : IManager
    {
        void ManagerUpdate();
    }

    public interface IManagerLateUpdate : IManager
    {
        void ManagerLateUpdate();
    }

    public interface IManagerFixedUpdate : IManager
    {
        void ManagerFixedUpdate();
    }
}