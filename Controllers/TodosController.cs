using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using TpTodo.Mappers;
using TpTodo.Models;
using TpTodo.Services;
using TpTodo.ViewModels;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TpTodo.Controllers
{
    public class TodosController : Controller
    {
        ISessionManagerService session;

        public override void OnActionExecuting(ActionExecutingContext context)
        {
           if(HttpContext.Session.GetString("IsAuth") != "true")
           {
                context.Result = RedirectToAction("Login", "Auth");
            }
           base.OnActionExecuting(context);
        }

        public TodosController(ISessionManagerService session)
        {
            this.session = session;
        }
        public IActionResult Index()
        {
            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext);
            ViewBag.count = list.Count;
            return View(list);
        }
        public IActionResult Edit(int id)
        {
            var list = session.Get<List<Todo>>("todos", HttpContext) ?? new List<Todo>();

            var todo = list.FirstOrDefault(t => t.Id == id);
            if(todo == null)
                return NotFound();

            var vm = new TodoAddVM();
            {
                vm.Id = todo.Id;
               vm.Libelle = todo.Libelle;
               vm.Description = todo.Description;
               vm.DateLimite = todo.DateLimite;
                vm.State = todo.State;
            };
            return View(vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, TodoAddVM vm)
        {
            if(!ModelState.IsValid)
                return View(vm);

            var list = session.Get<List<Todo>>("todos", HttpContext);

            var todo = list.FirstOrDefault(t => t.Id == id);
            if(todo == null)
                return NotFound();

            TodoMapper.UpdateTodoFromVM(todo, vm);

            session.Add("todos", list, HttpContext);

            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var list = session.Get<List<Todo>>("todos", HttpContext);

            var todo = list.FirstOrDefault(t => t.Id == id);
            if (todo == null)
                return NotFound();

            list.Remove(todo);

            session.Add("todos", list, HttpContext);

            return RedirectToAction("Index");
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(TodoAddVM vm)
        {
            if(!ModelState.IsValid)
            {
                return View();
            }
            List<Todo> list;
            if(HttpContext.Session.GetString("todos") ==  null)
            {
                list = new List<Todo>();
            }
            else
            {
                list = session.Get<List<Todo>>("todos", HttpContext);
            }

                Todo todo = TodoMapper.GetTodoFromTodoAddVM(vm);

            list.Add(todo);

            session.Add("todos", list, HttpContext);

           return RedirectToAction("Index");
        }
    }
}
