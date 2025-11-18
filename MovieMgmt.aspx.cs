using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MovieApp
{
    public partial class MovieMgmt : System.Web.UI.Page
    {
        public static string stringConn = ConfigurationManager.ConnectionStrings["MovieConnString"].ConnectionString;

        SqlConnection conn = new SqlConnection(stringConn);
        protected void Page_Load(object sender, EventArgs e)
        {


            if (!IsPostBack)
            {
                try
                {
                    string sqlQuery = "SELECT movieID, name, director, rating FROM MOVIE";
                    SqlCommand cmd = new SqlCommand(sqlQuery, conn);

                    if (conn.State == System.Data.ConnectionState.Closed)
                        conn.Open();
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    MovieGridView.DataSource = dt;
                    MovieGridView.DataBind();

                    conn.Close();
                }
                catch (Exception ex)
                {
                    MessageLbl.Text = "Error: " + ex.Message;

                }
            }


        }

        protected void SaveBtn_Click(object sender, EventArgs e)
        {
            try
            {

                //insert query
                string sqlQuery = "INSERT INTO MOVIE (name, director, description, rating) VALUES (@name, @director, @description, @rating)";

                //initialize command
                SqlCommand cmd = new SqlCommand(sqlQuery, conn);
                //set paramaters
                cmd.Parameters.AddWithValue("@name", NameBox.Text.Trim());
                cmd.Parameters.AddWithValue("@director", DirectorBox.Text.Trim());
                cmd.Parameters.AddWithValue("@description", DescriptionBox.Text.Trim());
                cmd.Parameters.AddWithValue("@rating", RatingBox.Text.Trim());
                //save operations
                //open connection
                if (conn.State == System.Data.ConnectionState.Closed)
                    conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {

                    MessageLbl.Text = "Movie saved successfully";
                }
                else
                {
                    MessageLbl.Text = "Movie not saved";
                }
                //close connection
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageLbl.Text = "Error: " + ex.Message;

            }
        }
        public void displayMovies()
        {
            try
            {
                String sqlQuery = "SELECT movieID, name, director, rating FROM MOVIE";
                SqlCommand cmd = new SqlCommand(sqlQuery, conn);

                if (conn.State == System.Data.ConnectionState.Closed)
                    conn.Open();

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                sda.Fill(dt);
                MovieGridView.DataSource = dt;
                MovieGridView.DataBind();

                // close connection
                conn.Close();

            }
            catch (SqlException ex)
            {
                MessageLbl.Text = "Theres a problem displaying movies: " + ex.Message.ToString();
            }
        }

        protected void MovieGridView_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditView")
            {
                String movieID = e.CommandArgument.ToString();




                try
                {
                    string sqlQuery = "SELECT movieID, name, director, description, rating FROM MOVIE WHERE movieID=@movieID";
                    SqlCommand cmd = new SqlCommand(sqlQuery, conn);
                    cmd.Parameters.AddWithValue("movieID", movieID);

                    if (conn.State == System.Data.ConnectionState.Closed)
                        conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        MovieIDBox.Text = reader["movieID"].ToString();
                        NameBox.Text = reader["name"].ToString();
                        DirectorBox.Text = reader["director"].ToString();
                        DescriptionBox.Text = reader["description"].ToString();
                        RatingBox.Text = reader["rating"].ToString();
                    }

                    conn.Close();
                }

                catch (Exception ex)
                {
                    MessageLbl.Text = "Error: " + ex.Message;

                }
            }
            if (e.CommandName == "EditView")
            {
                String movieID = e.CommandArgument.ToString();


            }
        }
        protected void UpdateBtn_Click(object sender, EventArgs e)
        {


            if (MovieIDBox.Text.Trim().Length >= 1)
            {
                try
                {
                    String sqlQuery = "EXEC UpdateMovie @movieID, @name, @director, @description, @rating";
                    SqlCommand cmd = new SqlCommand(sqlQuery, conn);

                    cmd.Parameters.AddWithValue("@movieID", MovieIDBox.Text);
                    cmd.Parameters.AddWithValue("@name", NameBox.Text);
                    cmd.Parameters.AddWithValue("@director", DirectorBox.Text);
                    cmd.Parameters.AddWithValue("@description", DescriptionBox.Text);
                    cmd.Parameters.AddWithValue("@rating", RatingBox.Text);


                    if (conn.State == System.Data.ConnectionState.Closed)
                        conn.Open();

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected >= 1)
                    {
                        MessageLbl.Text = "Movie updated successfully.";

                        displayMovies();
                    }
                    else
                    {
                        MessageLbl.Text = "Movie not updated";
                    }

                    // close connection
                    conn.Close();

                }
                catch (SqlException ex)
                {
                    MessageLbl.Text = "There's a problem: " + ex.Message.ToString();
                }
            }
            else
            {
                MessageLbl.Text = "Please select a movie to update";
            }
        }
        protected void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (MovieIDBox.Text.Trim().Length >= 1)
            {
                try
                {
                    String sqlQuery = "EXEC DeleteMovie @movieID";
                    SqlCommand cmd = new SqlCommand(sqlQuery, conn);

                    cmd.Parameters.AddWithValue("@movieID", MovieIDBox.Text);

                    if (conn.State == System.Data.ConnectionState.Closed)
                        conn.Open();

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected >= 1)
                    {
                        MessageLbl.Text = "Movie deleted successfully.";

                        displayMovies(); // call display to refresh
                    }
                    else
                    {
                        MessageLbl.Text = "Movie not delete";
                    }

                    // close connection
                    conn.Close();

                }
                catch (SqlException ex)
                {
                    MessageLbl.Text = "There's a problem: " + ex.Message.ToString();
                }
            }
            else
            {
                MessageLbl.Text = "Please select an movie to delete";
            }
        }



    }

        

    }



