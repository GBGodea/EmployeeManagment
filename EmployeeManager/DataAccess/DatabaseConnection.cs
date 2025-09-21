using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using EmployeeManager.Models;

namespace EmployeeManager.DataAccess
{
    public class DatabaseConnection
    {
        private string connectionString;

        public DatabaseConnection()
        {
            connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"]?.ConnectionString;
        }

        public DatabaseConnection(string customConnectionString)
        {
            connectionString = customConnectionString;
        }

        public bool TestConnection()
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public List<Employee> GetEmployees(int? statusFilter = null, int? departmentFilter = null, 
                                         int? positionFilter = null, string lastNameFilter = null)
        {
            var employees = new List<Employee>();

            using (var connection = new SqlConnection(connectionString))
            {
                using (var command = new SqlCommand("sp_GetEmployees", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@StatusId", SqlDbType.Int) 
                    { Value = (object)statusFilter ?? DBNull.Value });
                    command.Parameters.Add(new SqlParameter("@DepartmentId", SqlDbType.Int) 
                    { Value = (object)departmentFilter ?? DBNull.Value });
                    command.Parameters.Add(new SqlParameter("@PositionId", SqlDbType.Int) 
                    { Value = (object)positionFilter ?? DBNull.Value });
                    command.Parameters.Add(new SqlParameter("@LastNameFilter", SqlDbType.VarChar, 100) 
                    { Value = (object)lastNameFilter ?? DBNull.Value });

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            employees.Add(new Employee
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("id")),
                                FirstName = reader.GetString(reader.GetOrdinal("first_name")),
                                SecondName = reader.GetString(reader.GetOrdinal("second_name")),
                                LastName = reader.GetString(reader.GetOrdinal("last_name")),
                                EmploymentDate = reader.IsDBNull(reader.GetOrdinal("date_employ")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("date_employ")),
                                TerminationDate = reader.IsDBNull(reader.GetOrdinal("date_uneploy")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("date_uneploy")),
                                StatusId = reader.GetInt32(reader.GetOrdinal("status")),
                                StatusName = reader.GetString(reader.GetOrdinal("status_name")),
                                DepartmentId = reader.GetInt32(reader.GetOrdinal("id_dep")),
                                DepartmentName = reader.GetString(reader.GetOrdinal("dep_name")),
                                PositionId = reader.GetInt32(reader.GetOrdinal("id_post")),
                                PositionName = reader.GetString(reader.GetOrdinal("post_name"))
                            });

                        }
                    }
                }
            }

            return employees;
        }

        public List<Status> GetStatuses()
        {
            var statuses = new List<Status>();

            using (var connection = new SqlConnection(connectionString))
            {
                using (var command = new SqlCommand("sp_GetStatuses", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            statuses.Add(new Status
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("id")),
                                Name = reader.GetString(reader.GetOrdinal("name"))
                            });
                        }
                    }
                }
            }

            return statuses;
        }

        public List<Department> GetDepartments()
        {
            var departments = new List<Department>();

            using (var connection = new SqlConnection(connectionString))
            {
                using (var command = new SqlCommand("sp_GetDepartments", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            departments.Add(new Department
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("id")),
                                Name = reader.GetString(reader.GetOrdinal("name"))
                            });
                        }
                    }
                }
            }

            return departments;
        }

        public List<Position> GetPositions()
        {
            var positions = new List<Position>();

            using (var connection = new SqlConnection(connectionString))
            {
                using (var command = new SqlCommand("sp_GetPositions", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            positions.Add(new Position
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("id")),
                                Name = reader.GetString(reader.GetOrdinal("name"))
                            });
                        }
                    }
                }
            }

            return positions;
        }

        public Dictionary<DateTime, int> GetStatistics(int statusId, DateTime startDate, DateTime endDate, bool isHired)
        {
            var statistics = new Dictionary<DateTime, int>();

            using (var connection = new SqlConnection(connectionString))
            {
                using (var command = new SqlCommand("sp_GetEmployeeStatistics", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@StatusId", SqlDbType.Int) { Value = statusId });
                    command.Parameters.Add(new SqlParameter("@StartDate", SqlDbType.DateTime) { Value = startDate });
                    command.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.DateTime) { Value = endDate });
                    command.Parameters.Add(new SqlParameter("@IsHired", SqlDbType.Bit) { Value = isHired });

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var date = reader.GetDateTime(reader.GetOrdinal("Date"));
                            var count = reader.GetInt32(reader.GetOrdinal("EmployeeCount"));
                            statistics[date] = count;
                        }
                    }
                }
            }

            return statistics;
        }

    }
}
