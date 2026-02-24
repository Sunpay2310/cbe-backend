using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace cbe_backend_2.Models
{
    public class CbesWeightMetadata
    {

    }

    [MetadataType(typeof(CbesTopicMetadata))]
    public partial class CbesWeight
    {
        // CREATE
        public CbesWeight Create(CbeDbContext db)
        {
            CreateBy = 1;
            UpdateBy = 1;
            CreateDate = DateTime.Now;
            UpdateDate =  DateTime.Now;
            IsDelete = false;
            IsLastDelete = false;

            db.CbesWeights.Add(this);
            db.SaveChanges();

            return this;
        }

        public void CreateSet(CbesWeight cbesWeight)
        {
            cbesWeight.CreateBy = 1;
            cbesWeight.UpdateBy = 1;
            cbesWeight.CreateDate = DateTime.Now;
            cbesWeight.UpdateDate =  DateTime.Now;
            cbesWeight.IsDelete = false;
            cbesWeight.IsLastDelete = false;

            foreach (CbesWeight sub_cbesWeight in cbesWeight.InverseHeaderCbesWeight)
            {
                sub_cbesWeight.CbesTopicId = cbesWeight.CbesTopicId;
                CreateSet(sub_cbesWeight);
            }
        }

        // READ
        public List<CbesWeight> GetAll(CbeDbContext db)
        {
            // List<CbesTopic> albums = db.CbesTopics.Include(i=>i.Songs).Include(img => img.AlbumCovers).Where(q => q.Active == true).ToList();
            List<CbesWeight> cbes_weights = db.CbesWeights.Where(q => q.IsDelete == false).ToList();
            return cbes_weights;
        }

        public CbesWeight GetOneByID(CbeDbContext db, int id)
        {
            // List<CbesTopic> albums = db.CbesTopics.Include(i=>i.Songs).Include(img => img.AlbumCovers).Where(q => q.Active == true).ToList();
            CbesWeight? cbes_weight = db.CbesWeights.Where(q => q.Id == id && q.IsDelete == false).FirstOrDefault();
            return cbes_weight ?? new CbesWeight();
        }
    
    
        // UPDATE
        public CbesWeight Update(CbeDbContext db)
        {
            UpdateDate =  DateTime.Now;
            // IsDelete = false;
            // IsLastDelete = false;

            db.CbesWeights.Update(this);
            db.SaveChanges();
            return this;
        }

        public void UpdateSet(CbesWeight cbesWeight, CbeDbContext db)
        {
            List<CbesWeight> updated_weights = InverseHeaderCbesWeight.ToList();

            // InverseHeaderCbesWeight.Clear();

            UpdateDate =  DateTime.Now;
            // IsDelete = false;
            // IsLastDelete = false;

            // recursion until it return null
            foreach (CbesWeight sub_weight in cbesWeight.InverseHeaderCbesWeight)
            {
                // if weight isn't new, then edit, otherwise create
                if(sub_weight.Id != 0) // if it's new but also deleted, ignore it
                {
                    CbesWeight sub_w = new CbesWeight().GetOneByID(db,sub_weight.Id);
                    sub_w.CbesTopicId = CbesTopicId;
                    sub_w.Issue = sub_weight.Issue;
                    sub_w.Weight = sub_weight.Weight;

                    // if delete, just update IsDelete columm
                    sub_w.IsDelete = sub_weight.IsDelete; // if input is null then its' false (not delete yet)

                    sub_w.UpdateSet(sub_weight, db);
                } else if ( sub_weight.IsDelete != true)
                {
                    CbesWeight sub_w = new CbesWeight()
                    {
                        CbesTopicId = CbesTopicId,
                        HeaderCbesWeightId = Id,
                        Issue = sub_weight.Issue,
                        Weight = sub_weight.Weight
                    };
                    sub_w.Create(db);
                    sub_w.UpdateSet(sub_weight, db);
                }
            }
        }    
    }
}