using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Rental_MVC_Project.Models
{
    public class RenterPropertyDB
    {
        string conString = ConfigurationManager.ConnectionStrings["TestCon"].ConnectionString;
        SqlConnection con;
        public RenterPropertyDB()
        {
            con = new SqlConnection(conString);
        }
        public List<PendingPropertyCls> GetApprovedProperties()
        {
            List<PendingPropertyCls> propertylist = new List<PendingPropertyCls>();
            try
            {
                SqlCommand cmd = new SqlCommand("sp_getApprovedProperties", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                while (sdr.Read())
                {
                    int propertyid = Convert.ToInt32(sdr["PropertyId"]);
                    var existing = propertylist.FirstOrDefault(a => a.propertyid == propertyid);
                    if (existing == null)
                    {
                        PendingPropertyCls ob = new PendingPropertyCls
                        {
                            propertyid = propertyid,
                            propertyname = sdr["PropertyName"].ToString(),
                            ownername = sdr["OwnerName"].ToString(),
                            categoryname = sdr["CatName"].ToString(),
                            listingtype = sdr["ListingType"].ToString(),
                            rentamount = Convert.ToDecimal(sdr["RentAmount"]),
                            saleprice = Convert.ToDecimal(sdr["SalePrice"]),
                            district = sdr["District"].ToString(),
                            city = sdr["City"].ToString(),
                            availability = sdr["Availability"].ToString(),
                            propertyimages = new List<PropertyImageCls>()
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
                        propertylist.Add(ob);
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
                return propertylist;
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
        public PendingPropertyCls GetApprovedPropertyDetails(int propertyid)
        {
            PendingPropertyCls ob = new PendingPropertyCls();
            try
            {
                SqlCommand cmd = new SqlCommand("sp_getApprovedPropertyDetails", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@propertyid", propertyid);
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                if (sdr.Read())
                {
                    ob.propertyid = Convert.ToInt32(sdr["PropertyId"]);
                    ob.ownerid = Convert.ToInt32(sdr["OwnerId"]);
                    ob.ownername = sdr["OwnerName"].ToString();
                    ob.catid = Convert.ToInt32(sdr["CatId"]);
                    ob.categoryname = sdr["CatName"].ToString();
                    ob.propertyname = sdr["PropertyName"].ToString();
                    ob.description = sdr["Description"].ToString();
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
                    ob.posteddate = Convert.ToDateTime(sdr["PostedDate"]);
                    ob.propertyimages = new List<PropertyImageCls>();
                    if (sdr["ImagePath"].ToString() != "")
                    {
                        PropertyImageCls img = new PropertyImageCls
                        {
                            imageid = Convert.ToInt32(sdr["ImageId"]),
                            imagepath = sdr["ImagePath"].ToString()
                        };

                        ob.propertyimages.Add(img);
                    }
                    while (sdr.Read())
                    {
                        if (sdr["ImagePath"].ToString() != "")
                        {
                            PropertyImageCls img = new PropertyImageCls
                            {
                                imageid = Convert.ToInt32(sdr["ImageId"]),
                                imagepath = sdr["ImagePath"].ToString()
                            };
                            ob.propertyimages.Add(img);
                        }
                    }
                }
                con.Close();
                return ob;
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
        public List<PendingPropertyCls> SearchApprovedProperties(string qry)
        {
            List<PendingPropertyCls> propertylist = new List<PendingPropertyCls>();
            try
            {
                SqlCommand cmd = new SqlCommand("sp_searchApprovedProperties", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@qry", qry);
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                while (sdr.Read())
                {
                    int propertyid = Convert.ToInt32(sdr["PropertyId"]);
                    var existing = propertylist.FirstOrDefault(a => a.propertyid == propertyid);
                    if (existing == null)
                    {
                        PendingPropertyCls ob = new PendingPropertyCls
                        {
                            propertyid = propertyid,
                            propertyname = sdr["PropertyName"].ToString(),
                            ownername = sdr["OwnerName"].ToString(),
                            categoryname = sdr["CatName"].ToString(),
                            listingtype = sdr["ListingType"].ToString(),
                            rentamount = Convert.ToDecimal(sdr["RentAmount"]),
                            saleprice = Convert.ToDecimal(sdr["SalePrice"]),
                            district = sdr["District"].ToString(),
                            city = sdr["City"].ToString(),
                            availability = sdr["Availability"].ToString(),
                            propertyimages = new List<PropertyImageCls>()
                        };
                        if (sdr["ImagePath"] != DBNull.Value)
                        {
                            ob.propertyimages.Add(new PropertyImageCls
                            {
                                imageid = Convert.ToInt32(sdr["ImageId"]),
                                imagepath = sdr["ImagePath"].ToString()
                            });
                        }
                        propertylist.Add(ob);
                    }
                    else
                    {
                        if (sdr["ImagePath"] != DBNull.Value)
                        {
                            existing.propertyimages.Add(new PropertyImageCls
                            {
                                imageid = Convert.ToInt32(sdr["ImageId"]),
                                imagepath = sdr["ImagePath"].ToString()
                            });
                        }
                    }
                }
                con.Close();
                return propertylist;
            }
            catch (Exception)
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
                throw;
            }
        }
        public List<ddlclass> GetCategory()//to display in search ddl
        {
            List<ddlclass> categorylist = new List<ddlclass>();
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT CatId, CatName FROM Category WHERE CatStatus = 1", con);
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                while (sdr.Read())
                {
                    ddlclass ob = new ddlclass
                    {
                        catid = Convert.ToInt32(sdr["CatId"]),
                        catname = sdr["CatName"].ToString()
                    };
                    categorylist.Add(ob);
                }
                con.Close();
                return categorylist;
            }
            catch (Exception)
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
                throw;
            }
        }
    }
}