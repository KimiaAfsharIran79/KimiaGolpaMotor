using DataAccess.Services;
using DomainModel.ViewModels.FileManagement;
using Microsoft.AspNetCore.Mvc;

namespace GolpaMotor.ViewComponents.FileManagement
{
    [ViewComponent(Name = "FileManagementList")]
    public class FileManagementListViewComponent:ViewComponent
    {
        private readonly IFileManagementRepository fileManagementRepository;

        public FileManagementListViewComponent(IFileManagementRepository fileManagementRepository)
        {
            this.fileManagementRepository = fileManagementRepository;
        }

        public async Task<IViewComponentResult> InvokeAsync(FileManagementSearchModel sm = null)
        {
            if (sm.FileTypeID == -1)
            {
                sm.FileTypeID = null;
            }
            sm ??= new FileManagementSearchModel();

            var r = await fileManagementRepository.Search(sm);
            return View(r);
        }

    }
}
