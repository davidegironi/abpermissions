#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Data.Model;
using System;
#if NETFRAMEWORK
using AB.Permissions.Model.Entity;
#else
using AB.Permissions.Model.Entity.Context;
#endif

namespace AB.Permissions.Model
{
    public class ABPermissionsModel : GenericDataModel
    {
        // Repositories
        public ApplicationsRepository Applications { get; private set; }
        public ModulesRepository Modules { get; private set; }
        public PermissionsRepository Permissions { get; private set; }
        public PermissionsMembersRepository PermissionsMembers { get; private set; }

        /// <summary>
        /// Initialize Permissions Model
        /// </summary>
        public ABPermissionsModel(bool loadExtCalls)
        {
            Type contextType = typeof(permissionsContext);
            object[] contextParameters = null;

            Initialize(loadExtCalls, contextType, contextParameters);
        }
    }
}
