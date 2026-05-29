# Helm-Based Kubernetes Deployment Guide

## Overview

This guide explains the complete Helm-based deployment architecture for the api-catalog-service with SQL Server.

## Architecture

```
Azure DevOps Pipeline
    ↓
1. Build & Test (.NET application)
2. Push to ACR (Docker image)
3. Deploy Helm Chart
    ├─ SQL Server Sub-Chart
    │  ├─ Namespace (sql-server)
    │  ├─ Secret (credentials)
    │  ├─ PVC (storage)
    │  ├─ StatefulSet (SQL Server 2022)
    │  └─ Service (ClusterIP)
    └─ API Catalog Service
       ├─ Namespace (api-catalog)
       ├─ Init Container (runs DB init script)
       ├─ Deployment (api-catalog-service)
       ├─ Service (ClusterIP)
       └─ ConfigMap (init scripts)
```

## File Structure

```
api-catalog-service-helm/
├── Chart.yaml                          # Main chart metadata
├── values.yaml                          # Main chart values
├── templates/
│   ├── deployment.yaml                 # App deployment with init container
│   ├── service.yaml                    # App service
│   ├── configmap.yaml                  # Connection strings
│   ├── init-script-configmap.yaml     # Database init scripts
│   ├── _helpers.tpl                    # Helper functions
│   └── ...
└── charts/
    └── sql-server/                     # SQL Server sub-chart
        ├── Chart.yaml
        ├── values.yaml
        └── templates/
            ├── namespace.yaml
            ├── secret.yaml
            ├── pvc.yaml
            ├── statefulset.yaml
            └── service.yaml
```

## How It Works

### 1. **Main Chart (api-catalog-service)**
   - Parent chart that deploys the API Catalog Service
   - Includes SQL Server as a dependency
   - Runs init container to initialize database before app starts

### 2. **SQL Server Sub-Chart**
   - Separate chart for SQL Server deployment
   - Automatically managed by Helm dependencies
   - Can be enabled/disabled via `sqlServer.enabled` value

### 3. **Init Container**
   - Runs BEFORE the main application container
   - Waits for SQL Server to be ready
   - Executes database initialization scripts
   - Creates database, login, and user

### 4. **Deployment Flow**
   ```
   1. Helm updates dependencies
   2. SQL Server chart is installed
   3. SQL Server pod starts
   4. Init container waits for SQL Server to be ready
   5. Init container runs initialization script
   6. Application container starts
   7. Application connects to initialized database
   ```

## Deployment Steps

### Step 1: Push Code
```bash
git add .
git commit -m "Deploy with Helm and SQL Server"
git push origin main
```

### Step 2: Azure DevOps Pipeline Runs Automatically
- Builds .NET application
- Pushes image to ACR
- Deploys everything via Helm

### Step 3: Monitor Deployment
```bash
# Watch the deployment
kubectl get pods -n api-catalog -w
kubectl get pods -n sql-server -w

# View logs
kubectl logs -n api-catalog -l app.kubernetes.io/name=api-catalog-service -f
kubectl logs -n sql-server -l app=sql-server -f
```

## Manual Deployment (for testing)

If you want to deploy locally without the pipeline:

```bash
# Update Helm dependencies
cd api-catalog-service-helm
helm dependency update

# Deploy with SQL Server
helm install api-catalog-service . \
  --namespace api-catalog \
  --set image.repository=nagpcontainer.azurecr.io/api-catalog-service \
  --set image.tag=latest \
  --set sqlServer.enabled=true \
  --create-namespace

# Verify
kubectl get all -n api-catalog
kubectl get all -n sql-server
```

## Key Components Explained

### Init Container
```yaml
initContainers:
- name: db-init
  # Waits for SQL Server
  # Runs initialization script
  # Must succeed before app container starts
```

**Why init container?**
- ✅ Database is ready before app connects
- ✅ Automatic initialization
- ✅ Pod won't start if initialization fails

### SQL Server Secret
```yaml
stringData:
  sa-password: "Test@1234567"        # SA admin password
  app-user: "appUser"                # App username
  app-password: "Test@7654321"       # App password
```

**Security Note:**
- Store these in Azure KeyVault for production
- Update values before deploying to production

## Customization

### Change SQL Server Password
Edit `api-catalog-service-helm/values.yaml`:
```yaml
sqlServer:
  enabled: true
```

Then in `api-catalog-service-helm/charts/sql-server/values.yaml`:
```yaml
sqlServer:
  saPassword: "YourNewPassword"

appUser:
  password: "YourAppPassword"
```

### Change Database Name
Edit `api-catalog-service-helm/charts/sql-server/values.yaml`:
```yaml
database:
  name: "YourDatabaseName"
```

### Change Storage Size
Edit `api-catalog-service-helm/charts/sql-server/values.yaml`:
```yaml
storage:
  size: 10Gi  # Change from 5Gi
```

## Troubleshooting

### Check Init Container Logs
```bash
kubectl logs -n api-catalog <pod-name> -c db-init
```

### Check SQL Server Pod
```bash
kubectl logs -n sql-server mssql-server-0
kubectl describe pod -n sql-server mssql-server-0
```

### Check if Init Completed
```bash
# Init container should show 'Completed'
kubectl get pods -n api-catalog -o wide

# View events
kubectl describe pod -n api-catalog <pod-name>
```

### Verify Database Connection
```bash
kubectl exec -it -n api-catalog <pod-name> -- /bin/bash
# Inside pod, test connection
curl http://localhost:8080/api/products
```

## Production Considerations

### Security
- ✓ Use Azure KeyVault for secrets
- ✓ Use RBAC for access control
- ✓ Don't hardcode passwords

### Backup & Recovery
- ✓ Configure persistent volume backups
- ✓ Implement database backup strategy
- ✓ Test recovery procedures

### Monitoring
- ✓ Enable container logs
- ✓ Set up alerts
- ✓ Monitor SQL Server health

### HA (High Availability)
- ✓ Increase SQL Server replicas
- ✓ Use managed databases for production
- ✓ Implement multi-region deployment

## Rolling Updates

### Update Application Image
```bash
helm upgrade api-catalog-service ./api-catalog-service-helm \
  --set image.tag=<NEW_BUILD_ID> \
  -n api-catalog
```

### Rollback to Previous Version
```bash
helm rollback api-catalog-service 1 -n api-catalog
```

### View Release History
```bash
helm history api-catalog-service -n api-catalog
```

## Cleanup

### Delete Entire Deployment
```bash
helm uninstall api-catalog-service -n api-catalog
```

### Delete Namespaces
```bash
kubectl delete namespace api-catalog
kubectl delete namespace sql-server
```

## Next Steps

1. **Push code to trigger pipeline**
2. **Monitor deployment in Azure DevOps**
3. **Access your service**:
   ```bash
   kubectl port-forward -n api-catalog svc/api-catalog-service 8080:8080
   # Visit: http://localhost:8080/swagger/ui/index.html
   ```

---

## Support

For issues:
1. Check pod logs: `kubectl logs -n api-catalog <pod-name>`
2. Check init container: `kubectl logs -n api-catalog <pod-name> -c db-init`
3. Check SQL Server: `kubectl logs -n sql-server mssql-server-0`
4. Describe pod: `kubectl describe pod -n api-catalog <pod-name>`

