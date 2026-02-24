using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace cbe_backend_2.Models
{
    public class CbesTopicMetadata
    {
       
    }

    [MetadataType(typeof(CbesTopicMetadata))]
    public partial class CbesTopic
    {
         // CREATE
        public CbesTopic Create(CbeDbContext db)
        {
            List<CbesWeight> cbesWeights = CbesWeights.ToList();

            CreateBy = 1;
            UpdateBy = 1;
            CreateDate = DateTime.Now;
            UpdateDate =  DateTime.Now;
            IsDelete = false;
            IsLastDelete = false;
            CbesWeights.Clear();

            db.CbesTopics.Add(this);
            db.SaveChanges();

            foreach(CbesWeight weight in cbesWeights)
            {
                weight.CbesTopicId = Id;
                weight.CreateSet(weight);
                weight.Create(db);
            }
            return this;
        }

        // READ
        public List<CbesTopic> GetAll(CbeDbContext db)
        {
            // List<CbesTopic> albums = db.CbesTopics.Include(i=>i.Songs).Include(img => img.AlbumCovers).Where(q => q.Active == true).ToList();
            List<CbesTopic> cbes_topics = db.CbesTopics.Where(q => q.IsDelete == false).ToList();
            return cbes_topics;
        }

        public CbesTopic GetOneByID(CbeDbContext db, int? id)
        {
            CbesTopic? cbes_topic = db.CbesTopics
                .Include(i => i.CbesWeights.Where(w => w.IsDelete == false))
                .Where(q => q.Id == id && q.IsDelete == false)
                .FirstOrDefault();
            return cbes_topic ?? new CbesTopic();
        }

        // UPDATE

        public CbesTopic Update(CbeDbContext db)
        {
            List<CbesWeight> cbesWeights = CbesWeights.ToList();

            // CreateBy = 1;
            UpdateBy = 1;
            // CreateDate = DateTime.Now;
            UpdateDate =  DateTime.Now;
            IsDelete = false;
            IsLastDelete = false;

            CbesWeights.Clear();

            db.CbesTopics.Update(this);
            db.SaveChanges();

            foreach(CbesWeight weight in cbesWeights)
            {
                 // if weight isn't new, then edit, otherwise create
                if(weight.Id != 0) // if it's new but also deleted, ignore it
                {
                    CbesWeight w = new CbesWeight().GetOneByID(db,weight.Id);
                    w.CbesTopicId = Id;
                    w.Issue = weight.Issue;
                    w.Weight = weight.Weight;
                    
                    // if delete, just update IsDelete columm
                    w.IsDelete = weight.IsDelete; // if input is null then its' false (not delete yet)

                    w.UpdateSet(weight, db);
                    w.Update(db);
                } else if ( weight.IsDelete != true)
                {
                    CbesWeight w = new CbesWeight()
                    {
                        CbesTopicId = Id,
                        Issue = weight.Issue,
                        Weight = weight.Weight
                    };
                    w.Create(db);
                    w.UpdateSet(weight,db);
                }
            }
            return this;
        }

        // DELETE
        public CbesTopic Delete(CbeDbContext db)
        {
            UpdateDate =  DateTime.Now;
            IsDelete = true;
            IsLastDelete = false;

            db.CbesTopics.Update(this);
            db.SaveChanges();
            return this;
        }
    }
}