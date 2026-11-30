using Microsoft.AspNetCore.Mvc;
using MediatR;
using Blogers.Application.BlogerUseCases.Queries;
using Blogers.Application.BlogerUseCases.Commands;

namespace Blogers.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BlogersController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<BlogersController> _logger;

        public BlogersController(IMediator mediator, ILogger<BlogersController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                _logger.LogInformation("Получение списка всех блогеров");
                var result = await _mediator.Send(new GetAllBlogersRequest());
                _logger.LogInformation("Успешно получен список блогеров, количество: {Count}", result?.Count() ?? 0);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении списка блогеров");
                return StatusCode(500, new { error = "Не удалось получить список блогеров", details = GetFullMessage(ex) });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                _logger.LogInformation("Получение блогера с Id={BlogerId}", id);
                var bloger = await _mediator.Send(new GetBlogerRequest(id));

                if (bloger == null)
                {
                    _logger.LogWarning("Блогер с Id={BlogerId} не найден", id);
                    return NotFound(new { error = "Блогер не найден", id });
                }

                _logger.LogInformation("Блогер с Id={BlogerId} успешно найден", id);
                return Ok(bloger);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении блогера с Id={BlogerId}", id);
                return StatusCode(500, new { error = "Не удалось получить блогера", details = GetFullMessage(ex) });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create(AddBlogerCommand command)
        {
            _logger.LogInformation("Попытка создания нового блогера: {@Command}", command);

            try
            {
                var result = await _mediator.Send(command);
                _logger.LogInformation("Блогер успешно создан: {Result}", result);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании блогера: {@Command}", command);
                return BadRequest(new
                {
                    error = "Не удалось создать блогера",
                    details = GetFullMessage(ex)
                });
            }
        }

        /// <summary>
        /// Разворачивает цепочку InnerException, чтобы показать реальную причину.
        /// </summary>
        private static string GetFullMessage(Exception ex)
        {
            var messages = new List<string>();
            var current = ex;
            while (current != null)
            {
                messages.Add(current.Message);
                current = current.InnerException;
            }
            return string.Join(" -> ", messages);
        }
    }
}