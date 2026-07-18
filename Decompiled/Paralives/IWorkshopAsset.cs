public interface IWorkshopAsset
{
	bool UserCreated { get; set; }

	long LastUploadTime { get; set; }

	bool IsFromWorkshop { get; set; }

	ulong PublishedFileId { get; set; }

	string CreatorId { get; set; }

	bool WorkshopOwnership { get; set; }

	long LatestFileWriteTime { get; set; }

	string WorkshopTitle { get; }

	string WorkshopTag { get; set; }

	string[] WorkshopUserTags { get; set; }

	string WorkshopDescription { get; set; }

	bool RefreshIfWorkshopFilesAreUpToDate();

	bool SetNewPreviewFile(string filePath);

	string GetPreviewFilePath();

	void PreUploadFileManipulation(string workingUploadingDirectory);

	void PostUploadFileManipulation(string workingUploadingDirectory);
}
