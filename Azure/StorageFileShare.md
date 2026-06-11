# Lab Notes: Introduction to Azure Files

## 1. Overview & Core Concepts

**Azure Files** is a fully managed cloud file share service accessible via industry-standard protocols like **SMB (Server Message Block)**, **NFS (Network File System)**, and **HTTP**.

As a sub-service of an **Azure Storage Account**, Azure Files automatically inherits all core platform features, including high availability, built-in security, data redundancy, and global scalability.
<img width="1024" height="1536" alt="Storage file share" src="https://github.com/user-attachments/assets/16cd6906-7a7c-4584-b54e-555f22efa8c8" />

---

## 2. Common Deployment Scenarios

### A. Lift-and-Shift Applications

* **The Goal:** Move on-premises applications to the cloud without redesigning code or changing architectures.
* **Mechanism:** Applications that depend on local file system drives (e.g., `D:\` or `/var/log`) can target an Azure File Share mapped as a local network drive.
* **Result:** To the OS and application, the files look and behave like local storage, but they are transparently saved directly to Azure via SMB.

### B. Replacing or Extending On-Premises File Servers (Hybrid)

* **The Goal:** Maintain local performance while leveraging the cloud's infinite capacity and durability.
* **Mechanism:** 1. An **Azure File Sync Agent** is installed on the local on-premises server.
2. A **Storage Sync Service** is provisioned in Azure to orchestrate data movement.
3. A **Sync Group** links the local server directories to the Azure File Share.
* **Result:** The local on-premises server acts as a high-speed local performance cache, while cold data is tiered and backed up seamlessly to Azure Files.

### C. Persistent Container Storage

* Azure File Shares can be easily mounted directly into containers running in **Azure Container Instances (ACI)** or **Azure Kubernetes Service (AKS)** to provide persistent stateful storage.

---

## 3. Provisioning Azure Files in the Portal

1. Navigate to the Azure Portal, click **Create a resource**, and search for **Storage Account** (searching directly for *Azure Files* only brings up *File Sync*).
2. Configure basic parameters: Select a Resource Group, provide a unique name, and choose your preferred Azure region. Leave remaining options as default.
3. Once deployed, open the resource, navigate to the **File shares** blade, and click **+ File share**.
4. Set a name (e.g., `demo-share`) and define a **Quota** (e.g., `10 GB` max limit). Click **Create**.

---

## 4. Connecting & Mounting File Shares

The easiest way to mount a share is via the **Connect** button inside the file share blade, which auto-generates platform-specific mounting scripts.

### Method 1: Windows Client (PowerShell or GUI)

#### A. Command Line (PowerShell)

1. Copy the auto-generated script from the portal (ensure you designate an open drive letter, like `P:`).
2. Execute the script within an elevated PowerShell terminal.
3. The script verifies outbound network connectivity on **Port 445** (SMB port), saves the storage credentials locally, and maps the network drive.

> ⚠️ **Important Security Note:** The default script uses `Azure\<storage-account-name>` as the username and the **Storage Account Root Access Key** as the password. This grants absolute administrative privileges and is ideal for server-to-server configurations but should be used cautiously for user endpoints.

#### B. Graphical Interface (GUI)

1. In the Azure portal, navigate to the file share **Properties** and copy the share **URL** (omit the initial `https:`).
2. Open **This PC** on your Windows environment, right-click, and select **Map network drive**.
3. Choose a drive letter and input the path using the format: `\\<storage-account-name>.file.core.windows.net\<share-name>`.
4. Check **Connect using different credentials**, click Finish, and enter your Storage Account Name and Key as the username/password.

### Method 2: Linux Client (Bash/SSH)

1. In the file share **Connect** pane, select **Linux** to generate the mounting script.
2. Connect to your Linux virtual machine over SSH.
3. Paste and run the bash script. It installs the necessary CIFS utilities and mounts the cloud share to a local directory (typically under `/mount/<storage-account-name>`).

---

## 5. Operations, Tools, & Advanced Features

### Data Management Tools

* **Azure Storage Explorer:** A desktop GUI client recommended for managing, dragging, and dropping bulk files into shares.
* **AzCopy:** A high-performance command-line utility optimized for copying large batches of files into Azure storage.
* **Azure CLI & PowerShell:** Fully supported for infrastructure automation.

### Data Protection: Share Snapshots (Versioning)

Azure Files offers a built-in point-in-time backup feature known as **Snapshots**.

* **Creation:** Navigate to **Operations > Snapshots** and click **Create snapshot**. It captures the exact state of the file share instantly.
* **Restoring via Windows client:** Users can right-click a file inside their mapped Windows drive, select **Properties**, navigate to **Previous Versions**, and independently restore an older version of a modified file.
* **Restoring via Azure Portal:** Administrators can view files within a specific snapshot time-slice and choose to **Restore** (overwrite) or restore as a **New copy** under a different file name.

### Enterprise Security: Identity Integration

For organizations attempting to replace corporate file servers, using the primary account access key is insecure. Azure Files supports **Identity-Based Authentication**:

* Integrates with Active Directory Domain Services (AD DS) or Microsoft Entra Domain Services.
* Allows users to connect securely using their own corporate credentials and maintains granular, directory-level access control permissions (NTFS ACLs).
