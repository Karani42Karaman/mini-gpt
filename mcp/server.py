# Simple MCP server exposing tools/resources using Flask
from flask import Flask, jsonify, request
from typing import Dict, List, Any

app = Flask(__name__)

# Available models configuration
AVAILABLE_MODELS = {
    'llama3': {
        'name': 'llama3',
        'displayName': 'Llama 3',
        'description': 'Meta\'nın Llama 3 modeli - genel amaçlı AI',
        'isImageModel': False
    },
    'llava': {
        'name': 'llava',
        'displayName': 'LLaVA',
        'description': 'Görsel anlama ve analiz için LLaVA modeli',
        'isImageModel': True
    },
    'mistral': {
        'name': 'mistral',
        'displayName': 'Mistral',
        'description': 'Mistral AI\'nın hızlı ve verimli modeli',
        'isImageModel': False
    },
    'codellama': {
        'name': 'codellama',
        'displayName': 'Code Llama',
        'description': 'Kod yazma ve analiz için özel model',
        'isImageModel': False
    }
}

def get_recent_notes() -> List[Dict[str, Any]]:
    """Get recent notes and tasks"""
    return [
        {'id': 1, 'title': 'Top deadline', 'content': 'Finish report by Friday.'},
        {'id': 2, 'title': 'Server note', 'content': 'Ollama scheduled for nightly pull.'}
    ]

def get_available_models() -> List[Dict[str, Any]]:
    """Get list of available AI models"""
    return list(AVAILABLE_MODELS.values())

def add_model(model_config: Dict[str, Any]) -> Dict[str, Any]:
    """Add a new model to the available models list"""
    global AVAILABLE_MODELS
    model_name = model_config.get('name')
    if model_name:
        AVAILABLE_MODELS[model_name] = model_config
        return {'success': True, 'message': f'Model {model_name} added successfully'}
    return {'success': False, 'message': 'Model name is required'}

def get_user(id: int) -> Dict[str, Any]:
    """Get user information by ID"""
    return {'id': id, 'name': 'Karani', 'role': 'developer'}

def get_models() -> Dict[str, Any]:
    """Get all available models"""
    return {'models': list(AVAILABLE_MODELS.values())}

# MCP-compatible HTTP endpoints
@app.route('/tools/run', methods=['POST'])
def run_tool():
    """MCP tool execution endpoint"""
    body = request.get_json() or {}
    tool = body.get('tool')
    
    if tool == 'get-recent-notes':
        return jsonify(get_recent_notes())
    elif tool == 'get-available-models':
        return jsonify(get_available_models())
    elif tool == 'add-model':
        args = body.get('args', {})
        return jsonify(add_model(args))
    
    return jsonify({'ok': True, 'tool': tool, 'args': body.get('args')})

@app.route('/resources/fetch', methods=['POST'])
def fetch_resource():
    """MCP resource fetching endpoint"""
    body = request.get_json() or {}
    resource = body.get('resource')
    
    if resource and resource.startswith('user://'):
        parts = resource.split('://')[1]
        try:
            user_id = int(parts)
            return jsonify(get_user(user_id))
        except:
            pass
    elif resource == 'models://list':
        return jsonify(get_models())
    
    return jsonify({'resource': resource, 'data': {}})

# Additional HTTP endpoints for direct access
@app.route('/models', methods=['GET'])
def list_models():
    """HTTP endpoint to get available models"""
    return jsonify(list(AVAILABLE_MODELS.values()))

@app.route('/models', methods=['POST'])
def add_model_http():
    """HTTP endpoint to add a new model"""
    model_config = request.get_json()
    result = add_model(model_config)
    return jsonify(result)

@app.route('/tools', methods=['GET'])
def list_tools():
    """List available MCP tools"""
    return jsonify([
        {
            'name': 'get-recent-notes',
            'description': 'Get recent notes and tasks'
        },
        {
            'name': 'get-available-models',
            'description': 'Get list of available AI models'
        },
        {
            'name': 'add-model',
            'description': 'Add a new model to the available models list'
        }
    ])

@app.route('/resources', methods=['GET'])
def list_resources():
    """List available MCP resources"""
    return jsonify([
        {
            'name': 'user://{id}',
            'description': 'Get user information by ID'
        },
        {
            'name': 'models://list',
            'description': 'Get all available models'
        }
    ])

@app.route('/')
def index():
    return "MCP-compatible server with dynamic model management running"

if __name__ == '__main__':
    app.run(host='0.0.0.0', port=8081)
