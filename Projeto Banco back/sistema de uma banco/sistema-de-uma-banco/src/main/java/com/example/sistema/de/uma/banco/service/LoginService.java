package com.example.sistema.de.uma.banco.service;

import com.example.sistema.de.uma.banco.dto.LoginDto;
import com.example.sistema.de.uma.banco.dto.LoginDto;
import com.example.sistema.de.uma.banco.entity.Cliente;
import com.example.sistema.de.uma.banco.repository.ClienteRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.security.crypto.bcrypt.BCryptPasswordEncoder;
import org.springframework.stereotype.Service;

@Service
public class LoginService {

    @Autowired
    private ClienteRepository clienteRepository;

    @Autowired
    private BCryptPasswordEncoder encoder;

    public String login(LoginDto dto) {

        Cliente cliente = clienteRepository.findByCpf(dto.getCpf());

        if (cliente == null) {
            return "CPF não encontrado";
        }

        boolean senhaValida = encoder.matches(dto.getSenha(), cliente.getSenha());

        if (!senhaValida) {
            return "Senha inválida";
        }

        return "Login realizado com sucesso!";
    }
}