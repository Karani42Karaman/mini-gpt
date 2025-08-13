# Simple MCP server exposing tools/resources using the official Python MCP SDK (FastMCP)
from mcp.server.fastmcp import FastMCP
from flask import Flask, jsonify, request

app = Flask(__name__)

mcp = FastMCP("MiniChatGPT-MCP")

@mcp.tool()
def get_recent_notes():
    return [
        {'id': 1, 'title': 'Top deadline', 'content': 'Finish report by Friday.'},
        {'id': 2, 'title': 'Server note', 'content': 'Ollama scheduled for nightly pull.'}
    ]

@mcp.resource("user://{id}")
def get_user(id: int):
    return {'id': id, 'name': 'Karani', 'role': 'developer'}

# Expose simple HTTP endpoints for demo clients (backend will call these)
@app.route('/tools/run', methods=['POST'])
def run_tool():
    body = request.get_json() or {}
    tool = body.get('tool')
    print("tool run  mpc server => " ,jsonify(tool))
    if tool == 'get-recent-notes':
        print("json  dönütüt =>", jsonify(get_recent_notes()))
        return jsonify(get_recent_notes())

    print("tool run  mpc server => " ,jsonify({'ok': True, 'tool': tool, 'args': body.get('args')}))  
    return jsonify({'ok': True, 'tool': tool, 'args': body.get('args')})

@app.route('/resources/fetch', methods=['POST'])
def fetch_resource():
    body = request.get_json() or {}
    resource = body.get('resource')
    if resource and resource.startswith('user://'):
        parts = resource.split('://')[1]
        try:
            user_id = int(parts)
            return jsonify(get_user(user_id))
        except:
            pass
    return jsonify({'resource': resource, 'data': {}})

@app.route('/')
def index():
    return "MCP server (FastMCP) mock running"

if __name__ == '__main__':
    app.run(host='0.0.0.0', port=8081)
