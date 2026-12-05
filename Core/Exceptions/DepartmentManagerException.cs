using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Exceptions
{
    public class DepartmentManagerException : Exception
    {
        public int StatusCode { get; }

        public DepartmentManagerException(string message, int statusCode = 400, Exception? innerException = null)
            : base(message, innerException)
        {
            StatusCode = statusCode;
        }

        public static DepartmentManagerException DbException(Exception ex) =>
            new DepartmentManagerException($"DbException: {ex.Message}: {ex.InnerException}", statusCode: 500, innerException: ex);

        public static DepartmentManagerException NoData() =>
            new DepartmentManagerException("NoData", statusCode: 404);

        public static DepartmentManagerException NoPermission() =>
            new DepartmentManagerException("NoPermission", statusCode: 400);
    }
}
