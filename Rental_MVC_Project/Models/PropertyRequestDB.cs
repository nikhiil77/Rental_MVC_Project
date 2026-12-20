using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Rental_MVC_Project.Models
{
    public class PropertyRequestDB
    {
        string conString = ConfigurationManager.ConnectionStrings["TestCon"].ConnectionString;
        SqlConnection con;
        public PropertyRequestDB()
        {
            con = new SqlConnection(conString);
        }
        public void InsertPropertyRequest(PropertyRequestCls clsobj)//insert into db
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_insertPropertyRequest", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@propertyid", clsobj.propertyid);
                cmd.Parameters.AddWithValue("@renterid", clsobj.renterid);
                cmd.Parameters.AddWithValue("@checkindate", (object)clsobj.checkindate ?? DBNull.Value);//when passimg a null value to sp
                cmd.Parameters.AddWithValue("@checkoutdate", (object)clsobj.checkoutdate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@message", clsobj.message);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch (Exception)
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
                throw;
            }
        }
        public List<PropertyRequestCls> GetRenterRequests(int renterid)//renter requests list
        {
            List<PropertyRequestCls> requestlist = new List<PropertyRequestCls>();
            try
            {
                SqlCommand cmd = new SqlCommand("sp_getRenterRequests", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@renterid", renterid);
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                while (sdr.Read())
                {
                    PropertyRequestCls ob = new PropertyRequestCls
                    {
                        requestid = Convert.ToInt32(sdr["RequestId"]),
                        propertyid = Convert.ToInt32(sdr["PropertyId"]),
                        renterid = Convert.ToInt32(sdr["RenterId"]),
                        //If the database contains a date/time value, we assign it to the model.i.e. after colon(:)
                        //If the database value is NULL,we assign C# null to the nullable property.i.e. after questionmark(?)
                        checkindate = sdr["CheckInDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(sdr["CheckInDate"]),
                        checkoutdate = sdr["CheckOutDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(sdr["CheckOutDate"]),
                        message = sdr["Message"].ToString(),
                        requestdate = Convert.ToDateTime(sdr["RequestDate"]),
                        status = sdr["Status"].ToString(),
                        ownerresponse = sdr["OwnerResponse"].ToString(),
                        visitdate = sdr["VisitDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(sdr["VisitDate"]),
                        visittime = sdr["VisitTime"] == DBNull.Value ? (TimeSpan?)null : (TimeSpan)sdr["VisitTime"],
                        propertyname = sdr["PropertyName"].ToString(),
                        ownername = sdr["OwnerName"].ToString(),
                        listingtype = sdr["ListingType"].ToString()
                    };
                    requestlist.Add(ob);
                }
                con.Close();
                return requestlist;
            }
            catch (Exception)
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
                throw;
            }
        }
        public List<PropertyRequestCls> GetOwnerRequests(int ownerid)//owner response lists to the requests
        {
            List<PropertyRequestCls> requestlist = new List<PropertyRequestCls>();
            try
            {
                SqlCommand cmd = new SqlCommand("sp_getOwnerRequests", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ownerid", ownerid);
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                while (sdr.Read())
                {
                    PropertyRequestCls ob = new PropertyRequestCls
                    {
                        requestid = Convert.ToInt32(sdr["RequestId"]),
                        propertyid = Convert.ToInt32(sdr["PropertyId"]),
                        renterid = Convert.ToInt32(sdr["RenterId"]),
                        checkindate = sdr["CheckInDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(sdr["CheckInDate"]),
                        checkoutdate = sdr["CheckOutDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(sdr["CheckOutDate"]),
                        message = sdr["Message"].ToString(),
                        requestdate = Convert.ToDateTime(sdr["RequestDate"]),
                        status = sdr["Status"].ToString(),
                        ownerresponse = sdr["OwnerResponse"].ToString(),
                        visitdate = sdr["VisitDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(sdr["VisitDate"]),
                        visittime = sdr["VisitTime"] == DBNull.Value ? (TimeSpan?)null : (TimeSpan)sdr["VisitTime"],
                        propertyname = sdr["PropertyName"].ToString(),
                        rentername = sdr["RenterName"].ToString(),
                        listingtype = sdr["ListingType"].ToString()
                    };
                    requestlist.Add(ob);
                }
                con.Close();
                return requestlist;
            }
            catch (Exception)
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
                throw;
            }
        }
        public void UpdatePropertyRequest(PropertyRequestCls clsobj)//owner updating after reviewing the requests
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_updatePropertyRequest", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@requestid", clsobj.requestid);
                cmd.Parameters.AddWithValue("@status", clsobj.status);
                cmd.Parameters.AddWithValue("@ownerresponse", (object)clsobj.ownerresponse ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@visitdate", (object)clsobj.visitdate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@visittime", (object)clsobj.visittime ?? DBNull.Value);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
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