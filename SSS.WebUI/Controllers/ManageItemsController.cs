using SSS.Common;
using SSS.Common.DTO;
using SSS.EF;
using SSS.Repository.Implementation;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageItemsController : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
        // GET: ManageItems
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Bind()
        {
            var items = _uow.ItemGroupItemListRepository.GetFromProc("ItemGroupItemList ");
            return View(items);
        }
        public ActionResult Crud(int id=0)
        {
            ItemDTO dto = new ItemDTO();
            if (id > 0)
            {
                var model = _uow.ItemRepository.GetByID(id);
                dto.Item_ID = model.Item_ID;
                dto.ItemName = model.ItemName;
                dto.ItemGroup_ID = model.ItemGroup_ID;
                dto.Description = model.Description;
            }
            BindDropDown();
            return View(dto);
        }
        [HttpPost]
        public string Crud(ItemDTO dto)
        {
            Item model = new Item();
            string result = string.Empty;
            model.Item_ID = dto.Item_ID;
            model.ItemName = dto.ItemName;
            model.ItemGroup_ID = dto.ItemGroup_ID;
            model.Description = dto.Description;
            try
            {
                if (dto.Item_ID > 0)
                {
                    _uow.ItemRepository.Update(model);
                }
                else
                {
                    _uow.ItemRepository.Insert(model);
                }
                _uow.Save();
            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }
            return result;
        }
        private void BindDropDown()
        {
            var itemGroup = _uow.ItemGroupRepository.Get();
            List<SelectListItem> itemGroupList = new SelectList(itemGroup, "ItemGroup_ID", "GroupTitle").ToList();
            ViewBag.ItemGroups = itemGroupList;
        }
    }
}