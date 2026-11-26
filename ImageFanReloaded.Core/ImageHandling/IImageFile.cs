using System;
using ImageFanReloaded.Core.ImageCore;
using ImageFanReloaded.Core.ImageHandling.ImageFileData;
using ImageFanReloaded.Core.Settings;

namespace ImageFanReloaded.Core.ImageHandling;

public interface IImageFile
{
	IImageFileData ImageFileData { get; }
	int ImageIndexInList { get; }
	int ImageCountInList { get; }

	ImageSize ImageSize { get; }
	bool IsAnimatedImage { get; }
	TimeSpan AnimatedImageSlideshowDelay { get; }

	bool HasImageReadError { get; }

	IImage GetImage(bool applyImageOrientation);
	(IImage, IImage) GetImageAndResizedImage(
		ImageSize viewPortSize,
		UpsizeFullScreenImageScalingFactor upsizeFullScreenImageScalingFactor,
		bool applyImageOrientation);

	void ReadImageFile(int thumbnailSize, bool applyImageOrientation);
	IImage GetThumbnail(int thumbnailSize, bool applyImageOrientation);

	void RefreshImageFileData();
	string GetBasicImageInfo(bool longFormat);

	void DisposeImageData();
}
