using SSS.EF;
using SSS.Repository.Implementation;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.Common.DTO;

namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageItemGroupsController : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
        // GET: ManageItemGroups
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Bind()
        {
            var itemGroup = _uow.ItemGroupRepository.Get();
            return View(itemGroup);
        }
        public ActionResult Crud(int id = 0)
        {
            ItemGroupDTO dto = new ItemGroupDTO();
            
            if (id > 0)
            {
                var model = _uow.ItemGroupRepository.GetByID(id);
                dto.ItemGroup_ID = model.ItemGroup_ID;
                dto.GroupTitle = model.GroupTitle;
                dto.Description = model.Description;
            }
            return View(dto);
        }
        [HttpPost]
        public string Crud(ItemGroupDTO dto)
        {
            ItemGroup model = new ItemGroup();
            string result = string.Empty;
            model.ItemGroup_ID = dto.ItemGroup_ID;
            model.GroupTitle = dto.GroupTitle;
            model.Description = dto.Description;
            try
            {
                if (dto.ItemGroup_ID > 0)
                {
                    _uow.ItemGroupRepository.Update(model);
                }
                else
                {
                    _uow.ItemGroupRepository.Insert(model);
                }
                _uow.Save();
            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }
            
            return result;
        }
    }
}