using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Rental_MVC_Project.Models
{
    public class GetPropertyDB
    {
        string conString = ConfigurationManager.ConnectionStrings["TestCon"].ConnectionString;
        SqlConnection con;
        public GetPropertyDB()
        {
            con = new SqlConnection(conString);
        }
        public List<PendingPropertyCls> GetPendingProperties()//for admin to approve and reject
        {
            List<PendingPropertyCls> pendinglist = new List<PendingPropertyCls>();//to add the property in a list 
            try
            {
                SqlCommand cmd = new SqlCommand("sp_getPendingProperties", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                while (sdr.Read())
                {
                    int propertyid = Convert.ToInt32(sdr["PropertyId"]);
                    var existing = pendinglist.FirstOrDefault(a => a.propertyid == propertyid);//search for property using property id as it has multiple records bcoz of multiple images
                    if (existing == null)//check whether property exists in the pendinglist
                    {
                        //create object to add the property into pending lists
                        var ob = new PendingPropertyCls
                        {
                            propertyid = propertyid,
                            propertyname = sdr["PropertyName"].ToString(),
                            description = sdr["Description"].ToString(),
                            categoryname = sdr["CatName"].ToString(),
                            listingtype = sdr["ListingType"].ToString(),
                            rentamount = Convert.ToDecimal(sdr["RentAmount"]),
                            saleprice = Convert.ToDecimal(sdr["SalePrice"]),
                            district = sdr["District"].ToString(),
                            city = sdr["City"].ToString(),
                            locality = sdr["Locality"].ToString(),
                            address = sdr["Address"].ToString(),
                            propertyimages = new List<PropertyImageCls>()//initialize object to avoid null reference error
                        };
                        if (sdr["ImagePath"].ToString() != "")//add images to the pending list of that property which we are adding rn.                                  
                        {
                            PropertyImageCls img = new PropertyImageCls
                            {
                                imageid = Convert.ToInt32(sdr["ImageId"]),
                                imagepath = sdr["ImagePath"].ToString()
                            };
                            ob.propertyimages.Add(img); //add one image first
                        }
                        pendinglist.Add(ob);
                    }
                    else//already that property exists in the pending list so to add remaining images
                    {
                        if (sdr["ImagePath"].ToString() != "")
                        {
                            PropertyImageCls img = new PropertyImageCls
                            {
                                imageid = Convert.ToInt32(sdr["ImageId"]),
                                imagepath = sdr["ImagePath"].ToString()
                            };
                            existing.propertyimages.Add(img);//add remaining images
                        }
                    }
                }
                con.Close();
                return pendinglist;
            }
            catch (Exception)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                throw;
            }
        }
        public List<PendingPropertyCls> GetOwnerProperties(int ownerid)//for owner to view and edit
        {
            List<PendingPropertyCls> ownerlist = new List<PendingPropertyCls>();
            try
            {
                SqlCommand cmd = new SqlCommand("sp_getOwnerProperties", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ownerid", ownerid);
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                while (sdr.Read())
                {
                    int propertyid = Convert.ToInt32(sdr["PropertyId"]);
                    var existing = ownerlist.FirstOrDefault(a => a.propertyid == propertyid);
                    if (existing == null)
                    {
                        var ob = new PendingPropertyCls
                        {
                            propertyid = propertyid,
                            propertyname = sdr["PropertyName"].ToString(),
                            categoryname = sdr["CatName"].ToString(),
                            listingtype = sdr["ListingType"].ToString(),
                            rentamount = Convert.ToDecimal(sdr["RentAmount"]),
                            saleprice = Convert.ToDecimal(sdr["SalePrice"]),
                            district = sdr["District"].ToString(),
                            city = sdr["City"].ToString(),
                            approvalstatus = sdr["ApprovalStatus"].ToString(),
                            availability = sdr["Availability"].ToString(),
                            posteddate = Convert.ToDateTime(sdr["PostedDate"]),
                            propertyimages = new List<PropertyImageCls>(),//initialize object to avoid null reference error
                            MyFacilities = new List<CheckBoxListHelper>()//initialize object to avoid null reference error
                        };
                        if (sdr["ImagePath"].ToString() != "")
                        {
                            PropertyImageCls img = new PropertyImageCls
                            {
                                imageid = Convert.ToInt32(sdr["ImageId"]),
                                imagepath = sdr["ImagePath"].ToString()
                            };
                            ob.propertyimages.Add(img);
                        }
                        ownerlist.Add(ob);
                    }
                    else
                    {
                        if (sdr["ImagePath"].ToString() != "")
                        {
                            PropertyImageCls img = new PropertyImageCls
                            {
                                imageid = Convert.ToInt32(sdr["ImageId"]),
                                imagepath = sdr["ImagePath"].ToString()
                            };
                            existing.propertyimages.Add(img);
                        }                          
                    }
                }
                con.Close();
                return ownerlist;
            }
            catch (Exception)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                throw;
            }
        }
        public PendingPropertyCls GetPropertyDetails(int propertyid)
        {
            PendingPropertyCls ob = new PendingPropertyCls();
            try
            {
                SqlCommand cmd = new SqlCommand("sp_getPropertyDetails", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@propertyid", propertyid);
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                if (sdr.Read())
                {
                    ob.propertyid = Convert.ToInt32(sdr["PropertyId"]);
                    ob.ownerid = Convert.ToInt32(sdr["OwnerId"]);
                    ob.catid = Convert.ToInt32(sdr["CatId"]);
                    ob.propertyname = sdr["PropertyName"].ToString();
                    ob.description = sdr["Description"].ToString();
                    ob.categoryname = sdr["CatName"].ToString();
                    ob.listingtype = sdr["ListingType"].ToString();
                    ob.rentamount = Convert.ToDecimal(sdr["RentAmount"]);
                    ob.depositamount = Convert.ToDecimal(sdr["DepositAmount"]);
                    ob.saleprice = Convert.ToDecimal(sdr["SalePrice"]);
                    ob.bedrooms = Convert.ToInt32(sdr["Bedrooms"]);
                    ob.bathrooms = Convert.ToInt32(sdr["Bathrooms"]);
                    ob.areasqft = Convert.ToDecimal(sdr["AreaSqFt"]);
                    ob.furnishing = sdr["Furnishing"].ToString();
                    ob.address = sdr["Address"].ToString();
                    ob.district = sdr["District"].ToString();
                    ob.city = sdr["City"].ToString();
                    ob.locality = sdr["Locality"].ToString();
                    ob.pincode = sdr["Pincode"].ToString();
                    ob.availability = sdr["Availability"].ToString();
                    ob.approvalstatus = sdr["ApprovalStatus"].ToString();
                    ob.posteddate = Convert.ToDateTime(sdr["PostedDate"]);
                    ob.propertyimages = new List<PropertyImageCls>();
                    ob.MyFacilities = new List<CheckBoxListHelper>();
                }
                con.Close();
                return ob;
            }
            catch (Exception)
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                throw;
            }
        }
        public List<CheckBoxListHelper> GetPropertyFacilities(int propertyid)
        {
            List<CheckBoxListHelper> facilitylist = new List<CheckBoxListHelper>();
            try
            {
                SqlCommand cmd = new SqlCommand("sp_getPropertyFacilities", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@propertyid", propertyid);
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                while (sdr.Read())
                {
                    CheckBoxListHelper ob = new CheckBoxListHelper
                    {
                        Value = sdr["FacilityId"].ToString(),
                        Text = sdr["FacilityName"].ToString(),
                        IsChecked = true
                    };
                    facilitylist.Add(ob);
                }
                con.Close();
                return facilitylist;
            }
            catch (Exception)
            {
                if (con.State == ConnectionState.Open) 
                { 
                    con.Close(); 
                }
                throw;
            }
        }
        public List<PropertyImageCls> GetPropertyImages(int propertyid)
        {          
            var imagelist = new List<PropertyImageCls>();
            try
            {
                SqlCommand cmd = new SqlCommand("sp_getPropertyImages", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@propertyid", propertyid);
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                while (sdr.Read())
                {
                    PropertyImageCls ob = new PropertyImageCls
                    {
                        imageid = Convert.ToInt32(sdr["ImageId"]),
                        imagepath = sdr["ImagePath"].ToString()
                    };
                    imagelist.Add(ob);
                }
                con.Close();
                return imagelist;
            }
            catch (Exception)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                throw;
            }
        }          
    }
}