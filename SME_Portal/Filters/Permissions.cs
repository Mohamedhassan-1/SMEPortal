using SME_Portal.Models.Enums;
using System.Reflection;

namespace SME_Portal.Filters
{
    public class Permissions
    {
        public static List<string> GeneratePermissionsList(string module)
        {
            var values = new List<string>();
            if (module == null) { return null; }
            Type classType;
            
            switch (module)
            {
                case "Admin":
                    classType = typeof(User);
                    values.AddRange(classType.GetAllPublicConstantValues<string>());
                    break;
                case "Broker":
                    classType = typeof(Broker);
                    values = classType.GetAllPublicConstantValues<string>();

                    classType = typeof(CommonPermissionBetweenBrokerAndUnderWriter);
                    values.AddRange(classType.GetAllPublicConstantValues<string>());
                    break;
                case "UnderWriter":
                    classType = typeof(UnderWriter);
                    values =classType.GetAllPublicConstantValues<string>();

                    classType = typeof(CommonPermissionBetweenBrokerAndUnderWriter);
                    values.AddRange(classType.GetAllPublicConstantValues<string>());
                    break;

                default:
                    break;
            }

            return values;


        }

        public static List<string> GenerateAllPermissions(string model)
        {
            var allPermissions = new List<string>();

            var modules = Enum.GetValues(typeof(Modules));

            foreach (var module in modules)
            {
                if(module == model)
                allPermissions.AddRange(GeneratePermissionsList(module.ToString()));
            }

            return allPermissions;
        }

        public static List<string> GenerateAllPermissions()
        {
            var allPermissions = new List<string>();

            var modules = Enum.GetValues(typeof(Modules));

            foreach (var module in modules)
                allPermissions.AddRange(GeneratePermissionsList(module.ToString()));

            return allPermissions;
        }
        public static class User
        {
            public const string View = "Permission.User.View";
            public const string Add = "Permission.User.Add";
            public const string Update = "Permission.User.Edit";
            public const string Delete = "Permission.User.Delete";
        }

        public static class Broker
        {
            public const string View = "Permission.Broker.View";
            public const string Add = "Permission.Broker.Add";
            public const string Update = "Permission.Broker.Edit";
            public const string Delete = "Permission.Broker.Delete";
            public const string AddMessage = "Permission.Broker.Delete";
            public const string Resubmit = "Permission.Broker.Resubmit";

        }
        public static class UnderWriter
        {
            public const string View = "Permission.UnderWriter.View";
            public const string Add = "Permission.UnderWriter.Add";
            public const string Update = "Permission.UnderWriter.Edit";
            public const string Delete = "Permission.UnderWriter.Delete";
            public const string Resubmit = "Permission.UnderWriter.Resubmit";

        }

        public static class CommonPermissionBetweenBrokerAndUnderWriter
        {
            public const string AddMessage = "Permission.CommonPermissionBetweenAndUnderWriter.Add";
            public const string ViewPolicyDetails = "Permission.CommonPermissionBetweenAndUnderWriter.ViewPolicyDetails";
            public const string GetAttachFile = "Permission.CommonPermissionBetweenAndUnderWriter.GetAttachFile";
        }
    }

    public static class TypeUtilities
    {
        public static List<T> GetAllPublicConstantValues<T>(this Type type)
        {
            return type
                .GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
                //  .Where(fi => fi.IsLiteral && !fi.IsInitOnly && fi.FieldType == typeof(T))
                .Select(x => (T)x.GetRawConstantValue())
                .ToList();
        }
    }



}
