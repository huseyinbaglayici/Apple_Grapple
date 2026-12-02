using UnityEngine;

namespace Project.Common.UI
{
    public interface ILoadingScreen
    {
        Awaitable ShowAsync();
        Awaitable HideAsync();
    }
}
