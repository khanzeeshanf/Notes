# OAuth 

OAuth is an open-standard authorization protocol that allows applications to access user data without requiring the user’s password.

`allows you to authorize one app or service to sign in to another without divulging private information, such as passwords. `

It enables secure delegated access, commonly seen in “Login with Google/Facebook” features.
<img width="1024" height="1536" alt="OAuth" src="https://github.com/user-attachments/assets/325b6be7-3b61-4b69-b340-f54c46c20b5e" />

- [ ] Prevents sharing passwords with third-party apps.
- [ ] Uses access tokens issued by an authorization server.
- [ ] Works over HTTP/HTTPS and supports web, mobile, and desktop apps.


**OAuth** stands for **Open Authorization**—not authentication, as it’s sometimes assumed to be.

OAuth does involve your identity, but its purpose is to grant permission to seamlessly connect to you with different apps and services without requiring you to create a new account

OAuth is designed to work with Hypertext Transfer Protocol (HTTP). It uses access tokens to prove your identity and allow it to interact with another service on your behalf.

## Example

To give one OAuth example, suppose that you are using Microsoft Teams as a collaboration tool and want to access more information about the people you’re working with, both inside and outside of your organization. You decide to enable the LinkedIn integration so you can learn more about people as you interact with them, without leaving Teams. Microsoft and LinkedIn would then use OAuth to authorize the linking of your accounts with your Microsoft identity.



## How does OAuth work?


`Access tokens are what make OAuth secure to use. An access token is a piece of data that contains information about the user and the resource the token is intended for. A token will also include specific rules for data sharing.`


OAuth consists of various key elements that together ensure the secure transfer of authorization data.
<img width="664" height="497" alt="image" src="https://github.com/user-attachments/assets/cca37627-b20b-42d0-8aa9-b03027db4c59" />
Source: Oracle

### OAuth scopes
OAuth scopes provide a way for a client to limit the amount of access they have to a user’s data. When requesting a token for access, a client can specify the scope of access required. Consequently, the user can clearly understand what they are permitting the client to do during the process of authorization.

### Participants in OAuth

**1- Resource Owner (User)**

The individual who owns the data and grants permission to share it

**2- OAuth Client (Third-Party Application)**

The application that requests access to the user’s data from the provider.
- [ ] Redirects the user to the provider for login
- [ ] Never sees the user’s password
- [ ] Uses access tokens to fetch data from APIs
- [ ] Must register with the provider to get a Client ID & Client Secret


**3- The Authorization Server** 
authenticates the Resource Owner and issues access tokens after receiving proper authorization. You can think of the Authorization Server as a gatekeeper for user data.

**4-The Resource Server** 
Manages the protected user’s accounts, dealing with protected resource requests using the access tokens.


### Tokens in OAuth
The OAuth protocol uses tokens, which allow a client to access the Resource Owner’s data. OAuth has two token types:

**An access token** is utilized by the Client to access the Resource Owner’s data. The Authorization Server issues the access token to the Client after proper authentication and authorization. The Client uses the access token to request the Resource Server.

**A refresh token** replaces the previous access token when it expires without requiring the Resource Owner to re-authenticate. The refresh token is usually issued along with the access token and employed when the access token becomes invalid.

## OAuth flows

**OAuth Flow Types**
**1- Authorization Code Flow**
  The user clicks on a login link in the web application.  
  The user is redirected to an OAuth authorization server, after which an OAuth login prompt is issued.  
  The user provides credentials according to the enabled login options.  
  Typically, the user is shown a list of permissions that will be granted to the web application by logging in and granting   consent.  
  The user is redirected to the application, with the authorization server providing a one-time authorization code.  
  The app receives the user’s authorization code and forwards it along with the Client ID and Client Secret, to the OAuth authorization server.  
  The authorization server generates an ID Token, Access Token, and an optional Refresh Token, before providing them them to the app.  
  The web application can then use the Access Token to gain access to the target API with the user’s credentials.  

**2-Client Credentials Flow**
The Client Credentials Flow allows applications to pass their Client Secret and Client ID to an authorization server, which authenticates the user, and returns a token. This happens without any user intervention.

. In these types of apps, the system authenticates and grants permission behind the scenes without involving the user, because the “user” is often a machine or service role. It doesn’t make sense to show a login prompt or use social logins.

`there are more flow`



## What Is OAuth used for?
OAuth is widely used across various applications and services to enable secure authorization and access control. Here are some common use cases:

**Third-party login integration:** OAuth is often used to allow users to log into a service using their credentials from another provider, such as Google, Facebook, or Twitter. This simplifies the login process for users and reduces the need for creating and remembering multiple passwords.  
**API authorization:** OAuth is commonly used for granting access to APIs. For instance, a user can permit an application to access their Google Drive files or post on their Twitter account on their behalf without sharing their login credentials.  
**Microservices communication**: In environments where multiple microservices need to communicate securely, OAuth tokens can be used to authenticate and authorize these interactions, ensuring that each service has the necessary permissions.


## OAuth evolution: 1.0 vs. 2.0 

**OAuth 1.0** was the first version of OAuth, and was a major step towards more convenient, secure authorization. However, it was a bit complex for developers to use and customize, due to its requirement for cryptographic signatures.

**OAuth 2.0** dropped cryptographic signatures in favor of SSL/TLS, thereby simplifying the protocol. It also introduced scopes and tokens, providing more refined access control.

Some security experts suggest that OAuth 2.0’s reliance on SSL/TLS for security makes it more susceptible to specific attack types.  

The original OAuth 1.0 was developed only for website  
Unfortunately, OAuth 1.0 can’t be upgraded to OAuth 2.0.  



## OAuth vs. other protocols 

**### SAML vs. OAuth**
SAML (Security Assertion Markup Language) and OAuth both ensure the secure exchange of information.  
However, they work differently. SAML mainly operates in the context of enterprise single sign-on (SSO), whereas OAuth is optimized for allowing third-party applications to access user data without sharing a password.

Whereas SAML uses XML for data formatting, OAuth employs JSON. Therefore, OAuth is lightweight and ideal for mobile applications. However, SAML’s capabilities are more extensive,

**OAuth vs. SSO**   

   SSO allows users to authenticate once and gain access to multiple applications without needing to log in separately to each one. This provides a seamless user experience and reduces the burden of managing multiple credentials. SSO typically relies on protocols such as SAML, OAuth, or OpenID Connect (OIDC) to manage the authentication process across different applications.

   OAuth is primarily focused on authorization, allowing third-party applications to access user data without exposing passwords. While OAuth can be a component of an SSO solution, it does not provide the complete SSO experience on its own. Instead, OAuth can enable specific applications to act on behalf of the user, leveraging tokens to access resources securely.


**OAuth vs. OpenID**
OpenID is a protocol for SSO that, unlike SAML, focuses on federated identity, thereby allowing users to rely on the same credentials across different sites.  

 The difference is that while OAuth is used for authorization to access resources, OIDC is used for authentication of a person’s identity. Both have a role to play in enabling two unrelated apps to share information without compromising user data.  
 
Identity providers typically use OAuth 2.0 and OIDC together. OIDC was developed specifically to enhance the capabilities of OAuth 2.0 by adding an identity layer to it. Because it’s built on OAuth 2.0, OIDC isn't backwards compatible with OAuth 1.0.

**OAuth vs. JWT**  

JWT (JSON Web Token) is a compact, URL-safe way of representing claims to be communicated between two parties. The JSON structure includes assertions that are digitally signed with a Message Authentication Code (MAC) and/or encrypted.

  
OAuth 2.0 is a protocol that allows a user to grant limited access to their resources on one site, to another site, without having to expose their credentials. When compared to JWT, OAuth is a protocol that uses JWT as a means to maintain and transfer information between parties



## Microsoft Entra ID
Microsoft Entra ID (formerly Azure Active Directory) acts as a full-featured OAuth 2.0 authorization server and OpenID Connect (OIDC) identity provider

