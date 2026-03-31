using BlazorAppISIKM.Models;
using BlazorAppISIKM.Service;
using Microsoft.AspNetCore.Mvc;

namespace BlazorAppISIKM.Controlleurs
{
    public class MemoireController : ControllerBase
    {

        IMemoireService _memoire;

        public MemoireController(IMemoireService memoire)
        {
            _memoire = memoire;
        }

        [HttpGet]  
        [Route("api/Memoire/Index")]
        public IEnumerable<Memoire> Index()
        {
            return _memoire.GetAllMemoires();
        }

        [HttpPost]  
        [Route("api/Memoire/Create")]
        public void
        Create([FromBody] Memoire memoire)
        {
            if (ModelState.IsValid)
                this._memoire.AddMemoire(memoire);
        }

        [HttpGet]  
        [Route("api/Memoire/Details/{id}")]
        public Memoire Details(int id)
        {
            return _memoire.GetMemoireData(id);
        }


        [HttpPut]  
        [Route("api/Employee/Edit")]
        public void
         Edit([FromBody] Memoire memoire)
        {
            if (ModelState.IsValid)
                this._memoire.UpdateMemoire(memoire);
        }

        [HttpDelete]  
        [Route("api/Memoire/Delete/{id}")]
        public void Delete(int id)
        {
            _memoire.DeleteMemoire(id);
        }

    }
}

