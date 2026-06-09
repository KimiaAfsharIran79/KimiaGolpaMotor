//using ApplicationService.AdminServices;
//using DomainModel.ViewModel.Brand;
//using DomainModel.ViewModel.Feature;
using DomainModel.ViewModels.FileManagement;
using Microsoft.AspNetCore.Mvc;

namespace GolpaMotor.ViewComponents.FileManagement
{
    [ViewComponent(Name = "FileManagementList")]
    public class FileManagementListViewComponent:ViewComponent
    {
        //private readonly IFileManagementApplication fileManagementApplication;

        //public FileManagementListViewComponent(IFileManagementApplication fileManagementApplication)
        //{
        //    this.fileManagementApplication = fileManagementApplication;
        //}

        //public async Task<IViewComponentResult> InvokeAsync(FileManagementSearchModel sm = null)
        //{
        //    if (sm.FileTypeID == -1)
        //    {
        //        sm.FileTypeID = null;
        //    }
        //    sm ??= new FileManagementSearchModel();

        //    var r = await fileManagementApplication.Search(sm);
        //    return View(r);
        //}

    }
}
