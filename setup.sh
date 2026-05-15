#!/bin/bash
# ================================================================
# setup.sh – APalavra.Premium v1.0
# Script interativo para configurar e executar o projeto.
# Execute no diretório raiz do repositório.
# ================================================================

set -e

# Cores para output
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
RED='\033[0;31m'
NC='\033[0m' # No Color

echo -e "${GREEN}=========================================${NC}"
echo -e "${GREEN} APalavra.Premium – Setup e Execução${NC}"
echo -e "${GREEN}=========================================${NC}"
echo ""

# ---------------------------------------------------------------
# 1. Verificar .NET SDK
# ---------------------------------------------------------------
echo -e "${YELLOW}[1/5] Verificando .NET 8 SDK...${NC}"
if command -v dotnet &> /dev/null; then
    DOTNET_VERSION=$(dotnet --version)
    echo -e "${GREEN}✔ .NET SDK encontrado: v${DOTNET_VERSION}${NC}"
else
    echo -e "${RED}✘ .NET SDK não encontrado. Instale o .NET 8 SDK antes de continuar.${NC}"
    echo "   https://dotnet.microsoft.com/download/dotnet/8.0"
    exit 1
fi

# ---------------------------------------------------------------
# 2. Verificar estrutura do projeto
# ---------------------------------------------------------------
echo -e "${YELLOW}[2/5] Verificando estrutura do projeto...${NC}"
if [ -f "APalavra.Web/APalavra.Web.csproj" ]; then
    echo -e "${GREEN}✔ Projeto Web encontrado.${NC}"
else
    echo -e "${RED}✘ APalavra.Web/APalavra.Web.csproj não encontrado.${NC}"
    echo "   Certifique-se de estar no diretório raiz do repositório."
    exit 1
fi

# ---------------------------------------------------------------
# 3. Restaurar pacotes
# ---------------------------------------------------------------
echo -e "${YELLOW}[3/5] Restaurando pacotes NuGet...${NC}"
dotnet restore APalavra.Web/APalavra.Web.csproj
echo -e "${GREEN}✔ Pacotes restaurados.${NC}"

# ---------------------------------------------------------------
# 4. Compilar o projeto
# ---------------------------------------------------------------
echo -e "${YELLOW}[4/5] Compilando o projeto...${NC}"
dotnet build APalavra.Web/APalavra.Web.csproj --configuration Release
echo -e "${GREEN}✔ Compilação concluída.${NC}"

# ---------------------------------------------------------------
# 5. Executar (opcional)
# ---------------------------------------------------------------
echo ""
echo -e "${YELLOW}[5/5] Deseja executar a aplicação agora? (S/n)${NC}"
read -r resposta
if [[ "$resposta" =~ ^([sS]|[yY]|"")$ ]]; then
    echo ""
    echo -e "${GREEN}Iniciando APalavra Premium...${NC}"
    dotnet run --project APalavra.Web
else
    echo ""
    echo -e "${GREEN}✅ Setup concluído!${NC}"
    echo -e "   Para iniciar manualmente: ${YELLOW}dotnet run --project APalavra.Web${NC}"
fi
