# Azure AD B2C Custom Policies

This directory contains Azure AD B2C custom policies for Discord authentication in the WildGrowth application.

## 📁 Policy Files

- **[TrustFrameworkBase.xml](TrustFrameworkBase.xml)** - Base policy containing core claims, transformations, and technical profiles
- **[TrustFrameworkExtensions.xml](TrustFrameworkExtensions.xml)** - Extension policy that adds Discord OAuth provider and user journeys
- **[DiscordAuth.xml](DiscordAuth.xml)** - Relying party policy for Discord authentication flow

## ⚒️ Configuration

### 👮 Required Policy Keys
- `B2C_1A_TokenEncryptionKeyContainer` - Token encryption key
- `B2C_1A_TokenSigningKeyContainer` - Token signing key
- `B2C_1A_DiscordClientSecret` - Discord OAuth client secret

### 🔒 Environment Variables
Replace the following placeholders before deployment:
- `{{tenant-name}}` - Your Azure AD B2C tenant name
- `{{discord-client-id}}` - Discord application client ID
- `{{app-registration-object-id}}` - Object Id de l'app registration cliente
- `{{app-registration-client-id}}` - Client Id de l'app registration cliente

## 🛤️ Authentication Flow

1. User is redirected to Discord OAuth authorization
2. After Discord authentication, user profile is retrieved
3. System checks for existing user in Azure AD B2C
4. If new user, creates account with Discord identity
5. Issues JWT token with user claims

## ℹ️ Claims Returned

- `displayName` - Discord username
- `email` - Discord email address  
- `objectId` - Azure AD B2C user object ID
- `identityProvider` - Set to "discord.com"
- `authenticationSource` - Set to "socialIdpAuthentication"

## 🚀 Deployment
**Upload policies to Azure AD B2C in this order:**
1. TrustFrameworkBase.xml
2. TrustFrameworkExtensions.xml  
3. DiscordAuth.xml