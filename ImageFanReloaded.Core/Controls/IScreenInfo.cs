using System.Threading.Tasks;
using ImageFanReloaded.Core.ImageCore;

namespace ImageFanReloaded.Core.Controls;

public interface IScreenInfo
{
	Task<ImageSize> GetScaledScreenSize(object currentWindowObject);

	Task<ImageSize> GetHalfScaledScreenSize(object currentWindowObject);
}
