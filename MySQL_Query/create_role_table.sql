-- 1. Table: User
CREATE TABLE "User" (
    "id" CHAR(36) NOT NULL,
    "username" VARCHAR(100) NOT NULL,
    "email" VARCHAR(255) NOT NULL,
    "passwordHash" VARCHAR(256) NOT NULL,
    "isActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "createdAt" TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "updatedAt" TIMESTAMP WITH TIME ZONE NULL,
    PRIMARY KEY ("id"),
    UNIQUE ("username"),
    UNIQUE ("email")
);

-- 2. Table: Role
CREATE TABLE "Role" (
    "id" CHAR(36) NOT NULL,
    "name" VARCHAR(100) NOT NULL,
    "description" VARCHAR(255) NULL,
    "createdAt" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "updatedAt" TIMESTAMP NULL,
    PRIMARY KEY ("id"),
    UNIQUE ("name")
);

-- 3. Table: Permission
CREATE TABLE "Permission" (
    "id" CHAR(36) NOT NULL,
    "name" VARCHAR(150) NOT NULL,
    "description" VARCHAR(255) NULL,
    "createdAt" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "updatedAt" TIMESTAMP NULL,
    PRIMARY KEY ("id"),
    UNIQUE ("name")
);

-- 4. Table: RolePermission (Many-to-Many Join)
CREATE TABLE "RolePermission" (
    "roleId" CHAR(36) NOT NULL,
    "permissionId" CHAR(36) NOT NULL,
    "createdAt" TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY ("roleId", "permissionId"),
    CONSTRAINT "fk_role_permission_role" FOREIGN KEY ("roleId") 
        REFERENCES "Role"("id") ON DELETE CASCADE,
    CONSTRAINT "fk_role_permission_perm" FOREIGN KEY ("permissionId") 
        REFERENCES "Permission"("id") ON DELETE CASCADE
);

-- Index for lookup performance
CREATE INDEX "idx_role_permission_id" ON "RolePermission"("permissionId");

-- 5. Table: UserRole (Many-to-Many Join)
CREATE TABLE "UserRole" (
    "userId" CHAR(36) NOT NULL,
    "roleId" CHAR(36) NOT NULL,
    "assignedAt" TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY ("userId", "roleId"),
    CONSTRAINT "fk_user_role_user" FOREIGN KEY ("userId") 
        REFERENCES "User"("id") ON DELETE CASCADE,
    CONSTRAINT "fk_user_role_role" FOREIGN KEY ("roleId") 
        REFERENCES "Role"("id") ON DELETE CASCADE
);