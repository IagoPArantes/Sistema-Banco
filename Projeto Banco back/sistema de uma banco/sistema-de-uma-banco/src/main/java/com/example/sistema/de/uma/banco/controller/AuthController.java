package com.example.sistema.de.uma.banco.controller;

import com.example.sistema.de.uma.banco.dto.LoginDto;
import com.example.sistema.de.uma.banco.entity.Cliente;
import com.example.sistema.de.uma.banco.entity.Conta;
import com.example.sistema.de.uma.banco.repository.ClienteRepository;
import com.example.sistema.de.uma.banco.repository.ContaRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.security.crypto.bcrypt.BCryptPasswordEncoder;
import org.springframework.web.bind.annotation.*;

@RestController
@RequestMapping("/auth")
public class AuthController {

    @Autowired
    private ClienteRepository clienteRepository;

    @Autowired
    private ContaRepository contaRepository;

    @Autowired
    private BCryptPasswordEncoder encoder;

    @PostMapping("/login")
    public ResponseEntity<LoginDto> login(@RequestBody LoginDto dto) {

        Cliente cliente = clienteRepository.findByCpf(dto.getCpf());

        LoginDto response = new LoginDto();

        if (cliente == null) {
            response.setSucesso(false);
            response.setMensagem("CPF não encontrado");
            return ResponseEntity.ok(response);
        }

        boolean senhaValida =
                encoder.matches(dto.getSenha(), cliente.getSenha());

        if (!senhaValida) {
            response.setSucesso(false);
            response.setMensagem("Senha inválida");
            return ResponseEntity.ok(response);
        }

        // BUSCAR CONTA DO CLIENTE
        Conta conta = contaRepository.findByClienteId(cliente.getId());

        response.setSucesso(true);

        response.setNome(cliente.getNome());

        // DADOS DA CONTA
        response.setAgencia(conta.getAgencia());

        response.setNumeroConta(conta.getNumeroConta());

        response.setSaldo(conta.getSaldo());

        response.setMensagem("Login realizado com sucesso");

        return ResponseEntity.ok(response);
    }
}