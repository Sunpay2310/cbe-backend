using album_backend.Models;
using cbe_backend_2.Models;
using Microsoft.AspNetCore.Mvc;

namespace cbe_backend_2.Controllers;

[ApiController]
[Route("[controller]")]
public class CbesTopicController : ControllerBase
{
    private CbeDbContext _db = new CbeDbContext();
    private readonly ILogger<CbesTopicController> _logger;

    public CbesTopicController(ILogger<CbesTopicController> logger)
    {
        _logger = logger;
    }

    // TEMPLATE : TRANSACTION
    // start transaction
    // using var transaction = _db.Database.BeginTransaction();
    // try
    // {
    //         // commit
    //     transaction.Commit();
    // }
    // catch (Exception error)
    // {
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
    public IActionResult Create(CbesTopicCreateRequest cbes_topic)
    {
        // TRANSACTION
        // start transaction
        using var transaction = _db.Database.BeginTransaction();
        try
        {
            // CREATE TOPIC AND WEIGHT
            CbesTopic new_topic = new CbesTopic()
            {
                // Id = cbes_topic.Id,
                TopicEn = cbes_topic.TopicEn,
                TopicTh = cbes_topic.TopicTh,
                Acronym = cbes_topic.Acronym,
                CbesWeights = cbes_topic.CbesWeights
            };
            new_topic.Create(_db);

            // commit
            transaction.Commit();

            return Ok(new Response()
            {
                Status = 200,
                Message = "Topic Created",
                Data = new_topic
            });
        }
        catch (Exception error)
        {
            // rollback
            transaction.Rollback();
            return BadRequest(new Response
            {
                Status = 400,
                Message = "Internal Server Error",
                Data = error
            });
        }
    }

    // READ
    // [HttpGet(Name = "GetAllAlbums")]
    [HttpGet]
    public ActionResult GetAllTopics()
    {
        List<CbesTopic> topics = new CbesTopic().GetAll(_db);
        // return Ok(new Response
        // {
        //     Status = 200,
        //     Message = "",
        //     Data = albums
        // });
        return Ok(new Response()
        {
            Status = 200,
            Message = "",
            Data = topics
        });
    }

    [HttpGet("{id}", Name = "GetTopic")]
    public ActionResult<CbesTopic> GetTopic(int id)
    {
        var topic = new CbesTopic().GetOneByID(_db, id);
        return Ok(new Response()
        {
            Status = 200,
            Message = "",
            Data = topic
        });
    }

    // UPDATE
    [HttpPut]
    public IActionResult Update(CbesTopic cbes_topic)
    {
        using var transaction = _db.Database.BeginTransaction();
        try
        {
            CbesTopic edit_topic = new CbesTopic().GetOneByID(_db, cbes_topic.Id);
            edit_topic.TopicEn = cbes_topic.TopicEn;
            edit_topic.TopicTh = cbes_topic.TopicTh;
            edit_topic.Acronym = cbes_topic.Acronym;
            edit_topic.CbesWeights = cbes_topic.CbesWeights;
            edit_topic.Update(_db);
                
            // commit
            transaction.Commit();

            return Ok(new Response()
            {
                Status = 200,
                Message = "Topic Updated",
                Data = edit_topic
            });
        }
        catch (Exception error)
        {
            // rollback
            transaction.Rollback();
            return BadRequest(new Response
            {
                Status = 400,
                Message = "Internal Server Error",
                Data = error
            });
        }
    }

    // DELETE
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        using var transaction = _db.Database.BeginTransaction();
        try
        {
            CbesTopic removed_topic = new CbesTopic().GetOneByID(_db, id);
            removed_topic.Delete(_db);
                
            // commit
            transaction.Commit();

            return Ok(new Response()
            {
                Status = 200,
                Message = "Topic Deleted",
                Data = removed_topic
            });
        }
        catch (Exception error)
        {
            // rollback
            transaction.Rollback();
            return BadRequest(new Response
            {
                Status = 400,
                Message = "Internal Server Error",
                Data = error
            });
        }
    }
}
