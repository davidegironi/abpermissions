#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using AB.Data.Model;
using AB.Permissions.Model.Entity;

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
            Type contextType = typeof(permissionsEntities);
            object[] contextParameters = null;

            Initialize(loadExtCalls, contextType, contextParameters);
        }
    }
}
