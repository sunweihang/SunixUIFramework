using Cysharp.Threading.Tasks;

namespace SunixUIFramework
{
    public partial class BaseView
    {
        public void Close(bool tween = true, bool ignoreElse = false)
        {
            CloseAsync(tween).Forget();
        }

        public async UniTask CloseAsync(bool tween = true)
        {
            await InternalOnWindowCloseTween(tween);
            OnWindowClose();
        }
    }
}