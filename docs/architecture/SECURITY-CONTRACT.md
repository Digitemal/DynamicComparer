# Security contract

Paths expose only public readable instance properties and are never evaluated as code. Consumers must validate externally supplied paths against an application allowlist. Getters and custom comparers are executable consumer code; their side effects and exceptions remain the caller's responsibility. A bounded accessor cache limits arbitrary-path growth. Report vulnerabilities privately to the repository owner's GitHub security advisory contact; do not disclose exploitable details in public issues.
