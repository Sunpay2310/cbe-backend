using cbe_backend_2.Models;
using Microsoft.AspNetCore.Mvc;

namespace cbe_backend_2.Controllers;

[ApiController]
[Route("[controller]")]
public class CbesWeightController : ControllerBase
{
    private CbeDbContext _db = new CbeDbContext();
    private readonly ILogger<CbesWeightController> _logger;

    public CbesWeightController(ILogger<CbesWeightController> logger)
    {
        _logger = logger;
    }

    // TEMPLATE
    // // start transaction
    //         using var transaction = _db.Database.BeginTransaction();
    //         try
    //         {
    //              // commit
    //             transaction.Commit();
    //         }
    //         catch (Exception error)
    //         {
    //     // rollback
    //     transaction.Rollback();
    //     return BadRequest(new Response
    //     {
    //         Status = 400,
    //         Message = "Internal Server Error",
    //         Data = error
    //     });
    // }

    // CREATE
    [HttpPost]
    // public IActionResult Create(CbesTopicCreateRequest cbes_topic)
    // {
    //     CbesTopic new_topic = new CbesTopic()
    //     {
    //         Id = cbes_topic.Id,
    //         TopicEn = cbes_topic.TopicEn,
    //         TopicTh = cbes_topic.TopicTh,
    //         Acronym = cbes_topic.Acronym
    //     };
    //     new_topic.Create(_db);
    //     return Ok(new_topic);
    // }
    // [HttpPut]
    // public IActionResult Update(CbesTopic cbes_topic)
    // {
    //     CbesTopic edit_topic = new CbesTopic().GetOneByID(_db, cbes_topic.Id);
    //     edit_topic.TopicEn = cbes_topic.TopicEn;
    //     edit_topic.TopicTh = cbes_topic.TopicTh;
    //     edit_topic.Acronym = cbes_topic.Acronym;
    //     edit_topic.Update(_db);
    //     return Ok(edit_topic);
    // }

    // READ
    // [HttpGet(Name = "GetAllAlbums")]
    [HttpGet]
    public ActionResult GetAllWeights()
    {
        List<CbesWeight> weights = new CbesWeight().GetAll(_db);
        // return Ok(new Response
        // {
        //     Status = 200,
        //     Message = "",
        //     Data = albums
        // });
        return Ok(weights);
    }

    [HttpGet("{id}", Name = "GetWeight")]
    public ActionResult<CbesWeight> GetWeight(int id)
    {
        var weight = new CbesWeight().GetOneByID(_db, id);
        return Ok(weight);
    }
}
